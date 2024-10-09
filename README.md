# FileAutomation

The internal web site operations use to review what the overnight jobs loaded, re-queue failures and
upload corrections. ASP.NET Web Forms, targeting .NET Framework 4.8.

## Layout

| Path | Holds |
|---|---|
| `*.aspx` | the pages, with their code-behind and designer files |
| `Controls/` | shared user controls |
| `Services/` | the ASMX and WCF endpoints other systems call |
| `Handlers/` | generic handlers for file download and upload |
| `Business/`, `DataAccess/`, `Models/` | the server-side layers |
| `App_Data/` | the XSLT transforms and XSD schemas used by the file formats |
| `Scripts/`, `Content/` | client-side assets |
| `lib/` | assemblies committed directly into the repository |

There is no package manager for most of the third-party assemblies -- they are checked in under
`lib/` and referenced by path.
