# .NET data, performance and testing

Select by the work and the project's provider, runner and framework.
Apply the shared **Handle missing skills** policy to relevant gaps.
Use repository patterns where sufficient and state any limits on verification.

## EF Core

Use `dotnet-data:optimizing-ef-core-queries` to review EF Core query correctness
or performance. Follow the project's tenant, ownership and record-state
rules through filters, joins and writes. Test with rows that distinguish
the allowed and excluded cases. For example, a list of active invoices
needs an archived invoice and another tenant's invoice in the fixture.

Check which filters and projections run in the database, when results are
materialized, and whether the number of round trips grows with the row count.
For paging, check stable ordering and tied values across page boundaries.
For writes, identify the transaction boundary and expected result of a
concurrent change. Verify the persisted state after failure.

Use an isolated database with the application's provider for behaviour that
depends on translation, collation, constraints or transactions. If a test
double is all that is available, report which provider behaviour remains
unverified. See [EF Core testing strategies](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy).

## Performance

Choose the smallest investigation that can answer the question.

| Question | Specialist |
| --- | --- |
| Which parts of this hot path might cause extra work or allocations? | `dotnet-diag:analyzing-dotnet-performance` |
| Which runtime evidence would explain the observed slowdown? | `dotnet-diag:dotnet-trace-collect` for capture guidance within the permitted environment |
| How do two isolated operations compare in BenchmarkDotNet? | `dotnet-diag:microbenchmarking` |

Pick a caller-relevant measure such as latency, allocated bytes or SQL
commands per request. Compare the same inputs, data volume, build configuration
and environment before and after. Verify equivalent results. Label source-only
findings as hypotheses and leave gains unquantified without measurements.

## Test selection

Use the project's normal command for routine verification. Select from
`dotnet-test` only for the work at hand.

| Work | Skill |
| --- | --- |
| Design new cases, add coverage or repair test behaviour | `code-testing` |
| Correct existing MSTest assertions, lifecycle or configuration without designing new cases | `writing-mstest-tests` |
| Check whether tests detect a specific change or regression | `test-value-evidence` |
| Identify behaviour the existing suite could miss | `test-gap-analysis` |
| Audit practical problems such as ineffective assertions or flaky tests | `test-anti-patterns` |
| Conduct a requested formal test smell assessment | `test-smell-detection` |
| Resolve runner flags, filters or unexplained zero matches | `run-tests` |

For each required project and target framework, check the suite totals.
For a targeted run, verify the actual test names and any requested data
rows. A count alone can hide a different passing test. If a filter matched
nothing or selected the wrong cases, check discovery and runner syntax,
correct the selection and rerun. Report skipped or missing required cases
as unverified even if the process exited successfully. Rebuild missing or
stale outputs using the [.NET build workflow](dotnet-build-and-run.md).
