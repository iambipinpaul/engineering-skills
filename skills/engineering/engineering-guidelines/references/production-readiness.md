# Production readiness

Use the relevant checks when a change affects external calls, background
jobs, durable state or compatibility between deployed versions. Follow the
project's existing contracts, recovery procedures and operational limits.
Carry material decisions into the acceptance criteria.

## Trace failure and recovery

- Identify where each effect becomes durable or visible to another system.
  At each boundary, distinguish a confirmed success, a confirmed failure
  and an unknown outcome. Check what a caller sees and what survives a restart.
- Follow the operation's timeout budget. Pass the appropriate
  `CancellationToken` through cancellable work. If a caller disconnects after
  an effect takes place, establish who records or reconciles the outcome.
- Check which layer owns retries, including any client policy or queue
  redelivery. Bound attempts and delays. Retry only when the failure is
  transient and repeating the operation is safe. Resolve an uncertain outcome
  before repeating a non-idempotent action.

For example, an invoice provider can accept a send and lose the response.
If the contract guarantees deduplication during the agreed retry window,
reuse the same delivery key across attempts and restarts. Otherwise check
the provider's delivery status or flag the invoice for reconciliation.
If the required behaviour is open, take that choice to design review.

Use a test double that accepts the invoice and then times out. Check how many
deliveries occurred, what state was saved and what the next attempt does.
Use existing structured logs or metrics to distinguish attempts, unresolved
deliveries and recovery. Correlate events with a safe operation identifier.
Keep payloads, credentials and personal data out of diagnostics.

## Check compatibility during rollout

For a schema, API or message change, identify which readers and writers can
coexist. Check how older clients, queued messages and existing rows behave
during rollout and after a rollback. Where needed, stage compatible changes
before switching callers and removing the old form. If reverting the code
would leave incompatible data, describe the recovery plan and its limits.

Use isolated fixtures for verification. Keep deployments, migration execution,
access to production data and trace collection within their authorized scope.
