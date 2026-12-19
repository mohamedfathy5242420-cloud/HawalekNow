# P09 S05 — Docker clean-room review

Status: InReview
ExecutionStatus: Verified
VerificationStatus: Passed
SourceHead: 41d87228bbe6560677a5bc85858a8699978d78bb
UserApproval: Pending
ReviewStatus: Pending
V4: Pending

[CI50199455785](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/50199455785)
succeeded on this exact push head. Both jobs and every recorded step succeeded.
[The evidence](evidence/S05-ci.json) retains native summaries and sanitized
runtime proof. Local Windows Docker Linux remains Unavailable.

## Repeatable bootstrap

On Linux x64 with Git, Docker Engine, Python 3, OpenSSL, PowerShell 7, SDK
10.0.405 / runtimes 10.0.16 and Node 24.24.0 / npm, run from the committed source:

```bash
python3 backend/p09/run-clean-room.py --output /tmp/p09-clean-room-result.json
```

The output must be new. The [tool guide](../../backend/p09/README.md) describes
prerequisites, exact inner commands, the ownership guards and private outputs.
The [workflow](../../.github/workflows/p09-step-verification.yml) executes the
same entry point in its independent clean-room job.

The script cloned the exact HEAD without hardlinks or alternate objects. No
bin, obj, node_modules or local settings existed before bootstrap. From that
clone it ran forced locked restore, fresh direct/transitive audit of all seven
projects with zero findings, Release build, hook-free npm install/audit and the
collection check. SQL/FTS and API images were built without cache from pinned
sources. No application binary or old image was copied from the workspace.

## Proven packaging defect and regression

The private fixture has umask077 and explicitly restricts public tracked
appsettings inputs to600. The previous Dockerfile copied this metadata into
root-owned public configuration, which UID1654 could not read. The original CLI
reported FileAccess in configuration before source or seed work.

The new Dockerfile normalizes the public publish tree to755 directories and644
files. It does not touch runtime env, files, keys or private volumes. A separate
fresh comparison image used the actual prior Dockerfile from
`a5b7aa478a611c6c27194be56ec5813e3591e2ca` against the same new application source:

| Observation | Prior packaging | Corrected packaging |
| --- | --- | --- |
| Actual UID | 1654 | 1654 |
| appsettings.json and appsettings.Development.json | root-owned600 | root-owned644 |
| Configuration read exit code | 1, expected reproduced failure | 0, successful read |

The prior Dockerfile SHA256 is
`9d856e4901882fd11cf05042369d2b965fd0650c95fb476675e184d1338f48b6`.
The comparison image was used only to reproduce the permission defect. Actual
bootstrap and journeys used the corrected same-head API image. All three unique
image tags and both permission-probe containers were removed with owner checks.

## Actual runtime and journeys

- Docker28.0.4, new labelled internal network and two new owned volumes for SQL
  and API data. Three temporary host-loopback TCP relays supplied test access;
  no Docker host ports were published. API/Mailpit shared a network namespace,
  preserving Development SMTP at127.0.0.1:1025.
- All33 migrations applied from the clone to a new random database. Reference and
  Admin seed commands succeeded inside the fresh API image.
- Certificate-validated Kestrel HTTPS ran every88 distinct Postman item inside
  Docker:194 network executions including polling/CSRF,366 assertions, zero
  failed/skipped assertions or request errors. The separate standalone journey
  also passed all88 items with396 assertions. Counts vary with polling.
- Selected solution tests:370 Unit +55 Architecture +21 Integration =446 passed,
  zero failures/skips. Full format and existing P07/P08 contract checks passed.
- Actual .NET and ASP.NET runtimes were10.0.16, UID1654, non-root/read-only root,
  with rejected root writes. The two private directories were700 and all eight
  private data/key files were600, owned by1654. A short root initialization
  touched only the new API volume; the running API remained non-root.
- SQL restarted and API was removed/recreated on the same owned volumes without
  migration, seed or login. Old merchant session/store read returned200, old
  Admin private PNG returned200 with identical SHA256, and old protected CSRF
  reached the expected409 business conflict for a repeated final review.
- Development Scalar/OpenAPI returned200. In isolated Production configuration,
  liveness and the existing session returned200 while Scalar/OpenAPI returned404.
  This was a configuration probe, not a production deployment or mail test.
- Owned containers, volumes, network, relays, images and the marked clone were
  removed. No application database, workstation service or existing volume was
  used or cleaned.

## Failed attempts and limits

[ATTEMPTS](ATTEMPTS.md) and the four separately retained CI records preserve the
internal-network port assumption, original seed failure, unavailable replay
prototype and final FileAccess diagnosis. The replay prototype was removed.
Original CLI failure diagnostics now emit only bounded categories/numeric codes;
a regression rejects credential messages, exception data and line injection.
No required assertion, application/test timeout, rate limit or audit gate changed.

Raw Postman responses, OTP mail, env, cookie jar, private persistence state and
certificates stayed in mode-700 temporary storage with mode-600 files and were
removed. They were not Git or CI artifacts. No production schema, .NET package,
SDK or business change was introduced by this packaging fix.

Mailpit remains Development-only; production delivery is unverified and external
duplication is possible. GET alone captures no analytics. Final report retention
is an independent pending decision. This bounded CI result grants no production
SLA or ProductionReady. Personal Scalar/Postman trials and teaching remain
Deferred; UserApproval, ReviewStatus and V4 remain Pending.
