# Synthetic corpus

Every file in this repository is **generated test data**. There is no real company, no real
customer, no real credential and no real loan here. The names, connection strings and passwords
are invented and exist so that static-analysis tooling has something lifelike to find.

Regenerate it with `scripts/generate-fileauto-estate-xl.py` (deterministic for a given seed).

## What is planted here

- A `SqlDataSource` whose `ConnectionString` is `<%$ ConnectionStrings:ServicingDb %>` -- an attribute
  value that itself contains `>`, which defeats a naive attribute scan and silently drops every
  attribute after it, including the `SelectCommand` that names the tables.
- Pages whose only configuration read is in **markup**, so a C#-only scan sees no read site.
- An orphaned code-behind whose markup was deleted -- a false orphan here would be a class somebody
  deletes.
- A `.svc` whose implementing class is named differently from the file, resolvable only through
  `Service=`.
- A production password in the `Web.Release.config` transform.
- Vendored client assets (`jquery*`, `bootstrap*`, `knockout*`) alongside first-party scripts.
- Assemblies committed into `lib/`.
