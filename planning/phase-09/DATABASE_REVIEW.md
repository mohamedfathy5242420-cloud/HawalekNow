# P09-S02 — Database and recovery review

Status: InReview
Authorization: D035
UserApproval: Pending
ReviewStatus: Pending
V4: Pending
ExecutionStatus: Verified
VerificationStatus: Passed
SourceHead: 505407bbc57c8e2decb9756c8ad12f0b90152c11

## Review boundary

The review covers the existing module-owned EF configurations, primitive cross-schema constraints in migrations, the complete migration chain, and transaction/concurrency tests. No production schema, package or business change was required. Actual execution is bound to the successful exact-head CI below; compilation is recorded separately.

| Area | Reviewed invariant and implementation | Evidence |
| --- | --- | --- |
| Identity | Account-type-scoped identifiers and permanent reserved digests; stable identifier-key binding; session/OTP RowVersion and current access-state guards | IdentifierProtection, identity/session configurations; RegistrationTests, SessionTests, AccountSecurityTests and prior full-solution run |
| Merchants | One store per merchant; branch/store ownership keys; composite administrative references; RowVersion and owner-state locks in the owning transaction | Store/branch configurations and primitive migration FKs; BranchPersistenceTests, BranchHoursMigrationTests |
| Catalog | Unique ProductId/BranchId; nonnegative decimal(18,2) price and allowed availability; composite product/store and branch/store FKs; unique image slots/main image; product/listing RowVersion | ProductListingConfiguration and product/image migrations; CatalogConcurrencyTests, ProductDraftPersistenceTests, ProductTrashConcurrencyTests |
| Locations / reference data | City/governorate and area hierarchy integrity; catalog parent/activity and synonym uniqueness; geography SRID and spatial/search indexes | Existing P03/P06 schema tests; full baseline at the S01 source passed all1077 tests, separately from its failed Docker job |
| Favorites | Separate product/store ownership rows and idempotent writes under account locks; no cross-module entity navigation | P07 favorite migrations and existing concurrency/HTTP tests |
| Reports / Audit | Private attachment metadata and manual review RowVersion; review, audit and notification intention commit together; retained historical identifiers are not cascade-deleted as public content | ReportReviewTests, ReportNotificationTests, AuditInterceptorTests; recovered private PNG, report audit and notification ledger in the new drill |
| Analytics | Actor-scoped receipt uniqueness; valid kind/target constraints; filtered counted-window index and store/product aggregation index; locks isolate duplicate windows | P08 migrations and AnalyticsDeduplicationTests; replay with restored protected visitor cookie must retain one event |
| Outbox / jobs | State/NextAttemptAt and subject indexes; RowVersion/lease ownership; bounded retry and recovery; old nullable CorrelationId and additive defaults | OutboxAtomicityTests and OutboxRecoveryTests; restored pending v1 ciphertext must deliver through the real handler and Mailpit |

SQL transactions cover database state and intentions only. Files and SMTP are external effects; existing file compensation and outbox/ledger rules remain intact. Read queries do not add a global transaction or promise a cross-table snapshot. The review does not claim production capacity, a distributed transaction, or exactly-once external email.

## Repeatable isolated drills

`DatabaseRecoveryTests` has three independent fixtures:

1. A newly created empty database applies the entire migration chain, rolls back to0, reapplies, checks migration IDs, trusted/enabled FK/check constraints and indexes, and the full-text catalog. This rollback deliberately contains no business rows.
2. Synthetic P07-shaped Outbox/Audit rows with a real v1 encrypted payload upgrade through P08, return to the P07 predecessor, and reapply. Existing payload bytes and states must survive; new nullable values remain null and RecoveryAttempts defaults to0. This does not claim that rolling back populated Analytics is lossless: its Down drops those tables.
3. A fresh full database contains a published product, a real private report image, reviewed report/audit, a pending encrypted merchant notification, an authenticated session and an anonymous analytics receipt. The source Kestrel HTTPS host stops before backup. COPY_ONLY/CHECKSUM backup, RESTORE VERIFYONLY, RESTORE into a distinct random database with distinct physical files, and DBCC CHECKDB run against the isolated Linux SQL container. Every user-table count must match before application mutations. Files and the key ring copy to independent owned directories. A new TLS host must accept the restored session, return the exact private PNG SHA256, accept a visitor replay without a second event, and deliver the recovered encrypted intention through the actual SMTP transport to Mailpit. A different Outbox key must fail decryption.

These fixtures use `HAWALEKNOW_TEST_SQL` with Database=master on the run-owned SQL/FTS container. `SqlDatabase` creates a random `HN_P02_Test_…` source; the helper permits only that prefix on the same configured test server, checks the new `HN_P09_Restore_…` target is absent, and never uses WITH REPLACE. Backup/data/log files use the owned SQL container's `/var/opt/mssql/data/` directory. SQL commands have a120-second drill budget, established before execution; existing test or application timeouts are unchanged.

Cleanup is limited to the exact created random target, the source fixture it owns, and a verified `HN_P09_Recovery_…` temporary directory. The `.bak` stays inside the labelled CI SQL container until the existing exact-container cleanup. No application database or workstation SQL service is touched. Never point these tests at an application database or an unowned server.

After locked restore and Release build, run in the isolated CI service environment:

```powershell
dotnet test backend/HawalekNow.slnx --configuration Release --no-build --no-restore --filter 'FullyQualifiedName~DatabaseRecoveryTests|FullyQualifiedName~ArchitectureTests|FullyQualifiedName~UnitTests|FullyQualifiedName~BranchHoursMigrationTests|FullyQualifiedName~CatalogConcurrencyTests|FullyQualifiedName~ProductDraftPersistenceTests|FullyQualifiedName~ProductTrashConcurrencyTests|FullyQualifiedName~OutboxAtomicityTests|FullyQualifiedName~BranchPersistenceTests|FullyQualifiedName~SessionTests' --logger 'console;verbosity=normal'
```

Local Windows Docker Linux is Unavailable. The SQL drills are not recorded as locally Passed. Their console summaries include operations/counts/hashes, never connection strings, keys, credentials, cookies, plaintext payloads or mail contents. Failed attempts remain in [ATTEMPTS](ATTEMPTS.md).

## Recovery material outside SQL

| Material | Why SQL alone is insufficient | Required handling |
| --- | --- | --- |
| FileStorage root | Blobs, manifests and `.hawaleknow-owner` installation marker must agree with database references | Restore the complete matching file set, private ownership/permissions and marker; verify hashes and authorized reads. Do not recreate a marker over a populated foreign directory |
| Data Protection key ring | CSRF and protected anonymous visitor cookies need the existing keys and application discriminator | Preserve `HawalekNow` application name, keys and any wrapping material. Windows DPAPI additionally depends on the protecting account/machine context; copying XML to another machine alone is not proven sufficient |
| Identity:IdentifierKey | Permanent reservation digests and the database key binding depend on the stable key | Restore the original secret from the separately protected secret store; never regenerate against an existing database |
| Identity:OtpKey | Pending OTP validation depends on the original keyed digests | Restore through the protected secret channel, respecting existing expiry/attempt limits |
| Outbox:EncryptionKey | Pending v1 AES-GCM ciphertext is not readable with a replacement key | Preserve the32-byte secret and applicable historical keys; never put values in Git or evidence |
| Jwt:SigningKey, issuer/audience | Existing access tokens depend on their signing/configuration context | Preserve the reviewed configuration, or use an explicitly planned session-invalidation procedure; this drill retains it |
| Storage/SQL/TLS/SMTP infrastructure configuration | Credentials, mounts, CA/certificate material, host policy and delivery endpoint are not restored by the application database | Test secrets only here. Production hosting, wrapping, backup encryption/off-site storage and production SMTP remain separate unverified deployment work |

Analytics actor/receipt hashing has no additional configured secret; continuity of an existing anonymous browser depends on the protected cookie/key ring. Never merge anonymous history into a newly authenticated account. A successful development Mailpit delivery is not proof of production mail or an exactly-once guarantee. Final report retention remains a separate pending decision.

## Actual execution evidence

[CI49783341809](https://github.com/mohamedfathy5242420-cloud/HawalekNow/actions/runs/49783341809) succeeded on the SourceHead above:370Unit +55Architecture +39Integration =464 passed, zero failures/skips. All three recovery cases passed. [The evidence](evidence/S02-ci.json) preserves original native summaries cross-checked against fully qualified passed-case lines, the actual runtime drill summaries, audit and job steps.

The empty roundtrip exercised33 migrations and one full-text catalog with no disabled/untrusted constraints or disabled indexes. SQL inventory:24foreign keys,40check constraints,102indexes and20rowVersion columns. The independent restore matched all37user tables and58rows before application mutations; the source database counts also remained unchanged. CHECKDB and VERIFYONLY completed, the new API's resolved connection explicitly named the restored database, and TLS/session/private-image SHA256/visitor-receipt continuity plus real encrypted SMTP delivery passed. A wrong Outbox key was rejected with the documented AuthenticationTagMismatchException.

Test-only identifier/JWT/OTP/Outbox configuration was retained in the fixture process; the file store and Data Protection key ring were copied to independent owned directories. This verifies the required material's use, not external secret-store backup/recovery or production wrapping/TLS infrastructure. No whole-system recovery certification or production approval is granted.

[Attempt1](evidence/S02-ci-attempt1.json) remains Failed: its migrations/compatibility passed, while the restore case stopped at an incorrectly specified exact exception type before SMTP. The correction requires the narrower documented type; timeouts and all other restore assertions remain intact. See [ATTEMPTS](ATTEMPTS.md).
