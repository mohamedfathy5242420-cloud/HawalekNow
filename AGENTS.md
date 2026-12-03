# Repository instructions

Read `README.md` and the current project state before starting work. Follow the
existing scope, module boundaries, phase permissions, and Git workflow.

## Requests and handlers: mandatory file layout

This convention applies across the entire repository, including every backend
layer, every module, HTTP request models, and executable test fixtures.

- Put every request, command, and query in its own file.
- Put every handler in its own separate file, including MediatR, outbox,
  authorization, and exception handlers.
- The filename must exactly match the declared type: `CreateProductCommand.cs`,
  `CreateProductHandler.cs`, `DeleteAccountRequest.cs`, etc.
- A request or handler file contains only that type. Do not combine a request
  with its handler, validator, controller, service, or other requests/handlers.
  Do not nest requests or handlers inside test classes.
- HTTP input models follow the same rule regardless of suffix (`Form`, `Write`,
  or another name), including nested models used by the request body.
- The validator rule includes Identity password/user validators and test doubles,
  even when the type name does not end in `Validator`.
- Keep each validator in its own named file alongside its corresponding use case.
- Group Application use cases under
  `Modules/<Module>/Features/<Feature>/<UseCase>/`, with separate request,
  handler, and validator files in that folder.
- Keep module service interfaces in `Abstractions`, DTOs and input models in
  `Models`, and reusable input rules in `Validation`. Preserve the existing
  `Contracts` boundary for communication between modules.
- Keep Infrastructure implementations and API types in their owning layer and
  module. Extract test support types into `Fixtures/<Feature>/` rather than
  embedding them in test classes.
- Production namespaces must match directory paths. Preserve behavior, public
  type names, HTTP contracts, and dependency registration when reorganizing.
- Use clear formatting: one statement per line and multiline declarations/calls
  when necessary for readability. Do not recreate aggregate `*Requests.cs` files.

See `backend/CODE_ORGANIZATION.md` for examples. Run the Architecture checks,
appropriate affected tests, the solution build, and format verification before
reporting the work complete. Generated compiler output and generated migrations
are outside this source-layout rule.
