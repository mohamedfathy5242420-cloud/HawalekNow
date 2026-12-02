# Application code layout

This follows the repository-wide [code organization convention](../../CODE_ORGANIZATION.md)
and the root [agent instructions](../../../AGENTS.md), including API,
Infrastructure, and test request/handler files.

Application code belongs to its owning module under `Modules/<Module>`.

Each use case has a folder under `Features/<Feature>/<UseCase>`. Keep its command
or query, handler, and validator together, with one type per file and a filename
that exactly matches the type name. For example:

```text
Modules/Identity/
  Features/
    Accounts/
      MyCustomerIdentity/
        MyCustomerIdentityQuery.cs
        MyCustomerIdentityHandler.cs
    Registration/
      RegisterCustomer/
        RegisterCustomerCommand.cs
        RegisterCustomerHandler.cs
        RegisterCustomerValidator.cs
  Abstractions/
    IIdentityAccountQueries.cs
    IAccountRegistration.cs
  Models/
    CustomerIdentityInfo.cs
    RegistrationDetails.cs
  Validation/
    AccountTypeInput.cs
  Contracts/
    IAccountAccess.cs
```

- `Features`: commands, queries, handlers, and their validators, grouped by use case.
- `Abstractions`: service interfaces used by this module and implemented by Infrastructure.
- `Models`: DTOs, input models, and enums, each in its own named file.
- `Validation`: input rules shared by multiple use cases.
- `Contracts`: the existing public boundary for communication between modules.

Namespaces follow the directory path, as enforced by the architecture checks.
Keep existing type names when reorganizing files. MediatR and FluentValidation
discover handlers and validators through the Application assembly registration in
`Shared/DependencyInjection.cs`; moving files needs no per-handler registration.

Infrastructure implements the service interfaces under its corresponding module.
See [module boundaries](../../MODULES.md) for ownership and dependency rules.
