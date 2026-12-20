# Security review

Use the checks that apply when a change affects access, user input or
sensitive data. During planning, identify the caller, operation, resource
and expected outcome from the project's policies and existing tests. Carry
material decisions and checks into the acceptance criteria.

## Trace the operation

- Follow the request from the UI or API to the server operation that reads
  or changes data. Check where the server establishes identity and verifies
  permission for this action on this resource. In Blazor, `AuthorizeView`
  controls visibility. Check authorization in the server handler or API too.
- For tenant or ownership boundaries, trace how the server resolves the
  allowed scope. Check it against the requested resource and any related
  records. A tenant ID in a request needs verification against that scope.
- Validate input on the server. Accept only fields the caller may change
  and preserve server-managed values. Check that responses, errors and logs
  expose only the data appropriate for their audience. Keep credentials,
  tokens and sensitive payloads out of diagnostics and review evidence.

## Verify the boundary

For example, suppose only an approver in the invoice's tenant may approve
a draft. Test the server operation with an eligible approver, a colleague
without approval rights and an approver from a second tenant. Seed a draft
in the test database for each case so a missing record or invalid state
cannot mask a permission error.

Check the approved state on success. For each denial, verify the project's
expected response, no disclosure of invoice details, unchanged stored state
and no approval notification. If the UI also changed, check the button's
visibility separately. Report any path the available tests could not exercise.

See Microsoft's [Blazor security guidance](https://learn.microsoft.com/en-us/aspnet/core/blazor/security/)
and [resource-based authorization in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resource-based).
