"""Owned test-only TCP relays from host loopback to already verified container IPs."""
import asyncio
import ipaddress
import threading


def start_relays(targets):
    for address, port in targets.values():
        if not ipaddress.ip_address(address).is_private or not 1 <= port <= 65535:
            raise ValueError('Relay target must be an explicitly supplied private test address.')
    loop = asyncio.new_event_loop()
    thread = threading.Thread(target=loop.run_forever, daemon=True)
    servers = []
    connections = set()
    thread.start()

    async def copy(reader, writer):
        while data := await reader.read(65536):
            writer.write(data)
            await writer.drain()
        if writer.can_write_eof():
            writer.write_eof()

    async def relay(reader, writer, address, port):
        task = asyncio.current_task()
        connections.add(task)
        remote = None
        copies = []
        try:
            remote_reader, remote = await asyncio.open_connection(address, port)
            copies = [asyncio.create_task(copy(reader, remote)), asyncio.create_task(copy(remote_reader, writer))]
            await asyncio.gather(*copies)
        except (OSError, ConnectionError, asyncio.CancelledError):
            pass
        finally:
            for pending in copies:
                pending.cancel()
            if copies:
                await asyncio.gather(*copies, return_exceptions=True)
            for stream in [writer, remote]:
                if stream is not None:
                    stream.close()
                    try:
                        await stream.wait_closed()
                    except (OSError, ConnectionError):
                        pass
            connections.discard(task)

    async def open_servers():
        ports = {}
        for name, (address, port) in targets.items():
            async def forward(reader, writer, address=address, port=port):
                await relay(reader, writer, address, port)
            server = await asyncio.start_server(forward, '127.0.0.1', 0)
            servers.append(server)
            sockets = server.sockets
            if len(sockets) != 1 or sockets[0].getsockname()[0] != '127.0.0.1':
                raise RuntimeError('Relay did not bind exclusively to host loopback.')
            ports[name] = str(sockets[0].getsockname()[1])
        return ports

    async def close_servers():
        for server in servers:
            server.close()
        for server in servers:
            await server.wait_closed()
        active = list(connections)
        for task in active:
            task.cancel()
        if active:
            await asyncio.gather(*active, return_exceptions=True)

    def close():
        try:
            asyncio.run_coroutine_threadsafe(close_servers(), loop).result(timeout=10)
        finally:
            loop.call_soon_threadsafe(loop.stop)
            thread.join(timeout=10)
            if thread.is_alive():
                raise RuntimeError('Owned relay thread did not stop.')
            loop.close()

    try:
        ports = asyncio.run_coroutine_threadsafe(open_servers(), loop).result(timeout=10)
        return ports, close
    except BaseException:
        close()
        raise
