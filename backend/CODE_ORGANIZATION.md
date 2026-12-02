# Code organization

Every authored request and handler has its own file throughout the repository.
This includes Application commands/queries, API request bodies, Infrastructure
outbox handlers, authorization/exception handlers, and executable test fixtures.

The filename exactly matches the type name. A request or handler file contains
only that type; its handler, validator, controller, and service belong in separate
files. Requests and handlers are top-level types, including in tests.

## Application

Group related use cases by module and feature, then give each use case a folder:

```text
Modules/Catalog/
  Features/Products/CreateProduct/
    CreateProductCommand.cs
    CreateProductHandler.cs
    CreateProductValidator.cs
  Abstractions/
    IProductService.cs
  Models/
    ProductDto.cs
  Validation/
    ProductInput.cs
  Contracts/
    IProductActivityChanges.cs
```

Keep reusable input rules in `Validation` and each validator beside its use case.
`Abstractions` contains module service ports implemented by Infrastructure;
`Contracts` remains the public boundary between modules. Do not move implementation
types into `Contracts` to bypass the existing [module rules](MODULES.md).

## Other layers and tests

- API request models such as `DeleteAccountRequest.cs` are separate from controllers.
- The same applies to multipart forms (`StoreLogoForm.cs`, `ProductImageForm.cs`)
  and nested input models (`WorkingDayWrite.cs`, `OpeningPeriodWrite.cs`). The
  HTTP contract does not need a `Request` suffix to be covered by this rule.
- Infrastructure handlers such as `EmailOtpHandler.cs` are separate from delivery
  services, payload models, and background jobs.
- Test support types live in `Fixtures/<Feature>/`, with a separate named file for
  each request, handler, validator, and support type.
- Identity validators and their test doubles, including implementations of
  `IPasswordValidator<T>` and `IUserValidator<T>`, also have separate named files.
- Domain entities and service implementations retain their existing ownership;
  this convention does not change business rules or transaction boundaries.

Namespaces follow production directory paths. Preserve existing type names and
HTTP behavior when moving code. MediatR and FluentValidation continue to discover
Application handlers and validators through assembly registration.

## Verification and future work

The root [AGENTS.md](../AGENTS.md) applies this convention to future changes.
`RequestHandlerLayoutTests` checks authored source in `backend/src` and
`backend/tests` and rejects combined, nested, or incorrectly named request,
handler, and validator files. It discovers HTTP input types from controller
actions and their nested input models, checks Application feature placement and
production namespaces, and keeps test support under `Fixtures`. Separate negative
fixtures verify that these checks reject violations. Generated `bin`/`obj` output
and migrations are excluded.

```powershell
dotnet build backend/HawalekNow.slnx --configuration Release --no-restore --disable-build-servers -m:1
dotnet test backend/tests/ArchitectureTests/HawalekNow.ArchitectureTests.csproj --configuration Release --no-build --no-restore
dotnet format backend/HawalekNow.slnx --verify-no-changes --no-restore
```

Run the affected behavior tests as well. Keep future commands, queries, handlers,
and validators in this structure; do not introduce aggregate `*Requests.cs` files.

The [organization verification record](../planning/phase-05/organization-verification.json)
separates the current local checks under D024 from the earlier phase-delivery CI.
Reorganization alone does not approve or close P05 or authorize P06.

## Historical source links

Some phase reports describe the source before this organization rule. Links to
removed aggregate files in those historical records point to the corresponding
Git revision rather than a replacement file with different contents. Current
use cases are under `Features`, inputs/DTOs under `Models`, service ports under
`Abstractions`, reusable rules under `Validation`, and cross-module contracts stay
under `Contracts`. The organization change does not change HTTP JSON, public type
names, transaction boundaries, or the phase approval/merge gate.
