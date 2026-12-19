"""Read reachable Git text blobs; report locations, never matched secret values.

This deliberately limited pattern check is not an exhaustive secrets audit.
Requires Python 3 and Git. It does not modify Git, files under review, or refs.
"""

import argparse
import datetime
import json
from pathlib import Path
import re
import subprocess


def scan(root):
    git = ["git", "-c", f"safe.directory={root.as_posix()}"]
    extensions = {
        ".cs", ".json", ".md", ".ps1", ".yml", ".yaml", ".cjs", ".sh",
        ".props", ".targets", ".csproj", ".txt", ".config",
    }
    objects = {}
    listing = subprocess.check_output(
        git + ["rev-list", "--objects", "--all"], cwd=root
    ).decode("utf-8")
    for line in listing.splitlines():
        fields = line.split(" ", 1)
        if len(fields) == 2:
            path = Path(fields[1])
            if path.suffix.lower() in extensions or path.name == "Dockerfile":
                objects.setdefault(fields[0], fields[1])
    rules = {
        "private-key": rb"-----BEGIN (?:RSA |EC |OPENSSH )?PRIVATE KEY-----",
        "github-token": rb"\bgh[pousr]_[A-Za-z0-9]{30,}\b",
        "github-fine-grained-token": rb"\bgithub_pat_[A-Za-z0-9_]{50,}\b",
        "aws-access-key-id": rb"\bAKIA[A-Z0-9]{16}\b",
    }
    patterns = {name: re.compile(pattern) for name, pattern in rules.items()}
    findings = []
    total = 0
    with subprocess.Popen(
        git + ["cat-file", "--batch"], cwd=root,
        stdin=subprocess.PIPE, stdout=subprocess.PIPE,
    ) as process:
        for object_id, path in objects.items():
            process.stdin.write((object_id + "\n").encode("ascii"))
            process.stdin.flush()
            header = process.stdout.readline().decode("ascii").split()
            if len(header) != 3 or header[1] != "blob":
                raise RuntimeError("Unexpected Git object header.")
            size = int(header[2])
            data = process.stdout.read(size)
            if len(data) != size or process.stdout.read(1) != b"\n":
                raise RuntimeError("Incomplete Git object.")
            total += size
            for name, pattern in patterns.items():
                for match in pattern.finditer(data):
                    findings.append({
                        "gitBlob": object_id, "path": path,
                        "line": data[:match.start()].count(b"\n") + 1,
                        "rule": name,
                    })
        process.stdin.close()
        if process.wait() != 0:
            raise RuntimeError("Git blob reader failed.")
    return {
        "observedAt": datetime.datetime.now(datetime.timezone.utc).isoformat(),
        "sourceHead": subprocess.check_output(
            git + ["rev-parse", "HEAD"], cwd=root, text=True
        ).strip(),
        "scope": (
            "Recognizable private key, GitHub and AWS token patterns in text blobs "
            "reachable from current local refs. No values logged. Does not detect "
            "all secrets or inspect objects unreachable from those refs."
        ),
        "textBlobs": len(objects), "bytes": total,
        "rules": {name: pattern.decode("ascii") for name, pattern in rules.items()},
        "findings": findings,
    }


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument("--output", type=Path, required=True)
    arguments = parser.parse_args()
    report = scan(arguments.root.resolve())
    arguments.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(f"Scanned {report['textBlobs']} reachable text blobs; findings={len(report['findings'])}.")
    raise SystemExit(1 if report["findings"] else 0)
