# LocustHelper

An Azure Functions app that watches a volunteer shift-scheduling site and posts to Slack when someone declines a shift or a new wait-list entry appears, so coordinators don't have to keep checking the schedule by hand.

## How it works

1. A timer signs in to the scheduling site to keep the session active.
2. Every hour, two functions fetch the schedule for today and the next seven days.
3. Each declined shift or wait-list entry is compared with what is already stored in SQL Server.
4. New entries are saved and sent to the matching Slack workspace through a webhook, so each one is reported once.

```
Timer / HTTP trigger -> LocustManager -> scheduling site
                             |
                             +-> SQL Server (already seen?)
                             |
                             +-> SlackManager -> Slack webhook
```

## Built with

- C# and Azure Functions v4 (.NET 6, in-process model)
- SQL Server with Dapper, using parameterized queries
- Slack incoming webhooks with attachments
- `System.Text.Json`, including a custom converter for a field the site returns as either an object or an array
- xUnit

## Functions

| Function | Trigger | Purpose |
|---|---|---|
| `CheckForNewDeclinedShiftsHourly` | Hourly timer | Report new declined shifts |
| `CheckForNewWaitListShiftsHourly` | Hourly timer | Report new wait-list entries |
| `LocustUserHourlyLogin` | Timer | Keep the site session active |
| `CheckForNewDeclinedShifts` | HTTP | Run the declined-shift check now |
| `CheckForWaitListShifts` | HTTP | Run the wait-list check now |
| `LocustUserLogin` | HTTP | Sign in now |
| `ResendDeclinedShiftsToSlack` | HTTP | Resend stored declined shifts by ID |
| `RefreshShiftScheduleDB` | HTTP | Unfinished: export the full schedule |

## Project layout

| Folder | Contents |
|---|---|
| `Functions/` | Triggers |
| `Managers/` | Scheduling, wait-list, Slack and HTTP logic |
| `DAL/` | SQL Server access |
| `Models/`, `Mappers/` | Data types and mapping |
| `tests/` | Unit tests |

## Running it

You need the .NET 6 SDK, Azure Functions Core Tools v4, a SQL Server database, a Slack app with an incoming webhook, and an account on the scheduling site.

Create `local.settings.json`:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet",
    "sqldb_connection": "<SQL Server connection string>",
    "slackAppId": "<Slack app ID>"
  }
}
```

Create `locustSettings.json`:

```json
{
  "LocustSettings": {
    "LocustBaseURI": "<scheduling site URL>",
    "LocustLoginUserName": "<username>",
    "LocustLoginPassword": "<password>",
    "LocustCookie": "<session cookie>",
    "XNewRelicId": "<x-newrelic-id header value>"
  }
}
```

Both files are ignored by Git. The database needs the tables `LocustLocations`, `LocustDeclinedShifts`, `LocustWaitList` and `SlackOAuthCredentials`; the classes in `DAL/Models` and the queries in `DAL/` show most of their columns.

```bash
func start
```

## Tests

```bash
dotnet test tests/LocustHelper.Tests
```

The tests cover wait-list processing and parsing of the site's status data. They don't need a database, Slack or the scheduling site.

## Known limitations

- The HTTP functions allow anonymous access. Set them to `AuthorizationLevel.Function` before deploying.
- The project uses .NET 6 and the in-process model. A current deployment should move to a supported .NET version and the isolated worker model.
