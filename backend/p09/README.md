# P09 automated verification tools

These tools use generated test secrets and new, labelled resources. They do not
accept an existing application connection string or reuse a user's database or
volumes. Local Docker on the task's Windows host is unavailable; actual Docker
results must come from the source-linked Linux CI evidence.

## Prerequisites

Use Linux x64, Git, Python 3, OpenSSL, PowerShell 7, Docker Engine with Linux
containers, .NET SDK **10.0.405** with both runtimes **10.0.16**, and Node
**24.24.0** with npm. Docker, NuGet, npm and the pinned image/package sources must
be reachable. SQL Server requires sufficient RAM and disk; the CI SQL process
is configured with a 2048 MB memory limit. This is an isolated development drill,
not a production deployment.

## Fresh-clone bootstrap and Docker drill

From the root of the committed revision to verify:

```bash
python3 backend/p09/run-clean-room.py --output /tmp/p09-clean-room-result.json
```

The output path must be new. The command performs these steps from a new,
independent `git clone --no-hardlinks --no-checkout` and detaches its exact source
HEAD. It rejects existing bin, obj, node_modules and local configuration inputs.
It deliberately sets the two tracked public appsettings files to mode 600 in
that owned clone. This checks that image packaging supplies readable public
application artifacts instead of depending on the operator's checkout umask.

1. Check the selected SDK and both runtimes. Run forced locked restore, direct
   and transitive NuGet audit for all seven projects, and Release build.
2. Run `npm ci --prefix backend/p09 --ignore-scripts --no-fund`, npm audit, and
   `node backend/p09/build-collection.cjs --check`. Installation hooks stay off.
3. Build `docker/sql` and `backend/Dockerfile` with `--no-cache`, using their
   pinned base images. No previous application image or workspace build output
   supplies the application. Images receive unique local tags and owner/source
   labels; nothing is pushed to a registry.
   A separate comparison image uses the prior Dockerfile at
   `a5b7aa478a611c6c27194be56ec5813e3591e2ca` against the same fresh application
   source. Its UID-1654 configuration reads must fail with root-owned mode-600
   files; the corrected image must read root-owned mode-644 files successfully.
   This extra image is regression evidence only. It never substitutes for the
   corrected image used by the actual bootstrap and journeys. The fixed publish
   tree has public directories 755 / files 644; runtime private volumes retain
   directories 700 / files 600. The CI checkout retains history for the comparison.
4. Create a new internal network, SQL and API data volumes, SQL/FTS and pinned
   Mailpit containers. Apply all 33 migrations to a new random database from the
   clone. Run explicit reference and Admin seed commands inside the new image.
5. Generate a short-lived TLS certificate and private test configuration outside
   Git. Initialize only the new API volume, then run Kestrel HTTPS as UID 1654,
   with read-only root, a temporary `/tmp`, and persistent `/data` for private
   files, the Data Protection key ring and certificate.
6. Run all 88 Postman journey items over certificate-validated HTTPS. Mailpit and
   API share the owned Mailpit network namespace so Development SMTP still uses
   **127.0.0.1:1025**. Three temporary TCP relays bind host loopback only and
   forward opaque SQL, HTTPS and Mailpit HTTP traffic to container IPs verified
   against the exact owned network. Docker host ports are not published. The
   runtime network remains internal, without an external default route.
7. Inspect actual runtimes, UID, read-only rejection and private directory/file
   permissions. Restart SQL and recreate the API on the same owned volumes.
   Reuse the saved sessions, file hash and protected CSRF token without login or
   seed: merchant data and Admin attachment remain readable; a repeated final
   review reaches its expected 409 business conflict.
8. Probe isolated Production configuration: health/session work, while Scalar
   and OpenAPI are absent. This does not test production email or deploy a
   production service.
9. Stop only the three owned relays. Remove resources with the exact owner label, then only the marked clone
   directory and unique image tags. There is no prune or broad volume deletion.

The public JSON and `P09_CLEAN_ROOM_PROOF` contain counts and safe metadata only.
Raw Postman responses, cookie jar, environment, persistence state, OTP messages
and certificates stay in a mode-700 temporary directory with mode-600 files and
are removed. Never publish those private files as CI artifacts. Failed attempts
remain Failed even when some substeps passed. If interrupted externally, inspect
the exact owner label and temporary marker before manually removing any leftover
resource; never use a global cleanup command.

If an actual seed CLI fails, the harness retains only its bounded stage/category
and numeric error codes. It emits no exception messages, stack, settings or data.
The original CLI outcome remains Failed. A failed temporary replay prototype is
preserved in the attempt history and is not used by this bootstrap.

Docker's [container network documentation](https://docs.docker.com/engine/network/#container-networks)
explains namespace sharing. Docker 28.0.4 skips external port programming for
internal networks ([engine source](https://github.com/moby/moby/blob/v28.0.4/libnetwork/endpoint.go#L658));
the [host can access their bridge addresses](https://docs.docker.com/engine/network/port-publishing/#gateway-modes).
The relays retain internal network isolation and loopback-only host access.
The application Development SMTP loopback restriction is unchanged.

## Standalone HTTPS journey

After a Release build and the isolated npm install above:

```bash
python3 backend/p09/run-isolated.py --output /tmp/p09-journey-result.json
```

This uses its own new SQL/FTS and Mailpit containers and starts the built API as a
separate Kestrel process. It complements the Docker clean-room drill. See the
[journey review](../../planning/phase-09/E2E_JOURNEYS.md) and the importable
[collection](../postman/HawalekNow.P09.postman_collection.json). The tracked
[environment template](../postman/HawalekNow.P09.Local.postman_environment.json) has
blank values; secrets belong only in a private runtime copy. Official Postman
CLI 1.99.0 is pinned in the lockfile; its vendor terms and binary audit limits
are recorded in [PACKAGES](../PACKAGES.md).

Automated technical runs do not stand for the user's personal Scalar/Postman
trial or teaching session. Those remain Deferred until actually performed.

## Documentation walkthrough

[P09_OPERATIONS](../P09_OPERATIONS.md) documents configuration, HTTP contracts,
safe errors, operation/recovery and the remaining human checks. Run the static
source/link/config check with a new output path:

```bash
python3 backend/p09/verify-docs.py --output /tmp/p09-docs-check.json
```

Both runtime harnesses run `verify-api-docs.cjs` against the actual owned HTTPS
API with its trusted CA before Postman. It checks the generated cookie/policy
metadata, every mutation's CSRF documentation, every response's correlation
header, closed ProblemDetails schemas, critical media contracts, actual Scalar
HTML and actual safe404/405 responses. Static checks and this automated technical
walkthrough remain separate from a personal trial or teaching session.
