# .NET 8.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that a .NET 8.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 8.0 upgrade.
3. Upgrade `ABPermissionsClient/ABPermissionsClient.csproj`.
4. Upgrade `ABPermissionsClient.Test/ABPermissionsClient.Test.csproj`.

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

No projects are excluded.

### Project upgrade details

#### ABPermissionsClient/ABPermissionsClient.csproj modifications

Project properties changes:
- Target frameworks should be changed from `net472;netcoreapp3.1;net8.0` to `net472;netcoreapp3.1;net8.0;net8.0`, as recommended by analysis. Note: this recommendation repeats `net8.0`; confirm the desired list before execution.

#### ABPermissionsClient.Test/ABPermissionsClient.Test.csproj modifications

Project properties changes:
- Target frameworks should be changed from `net472;netcoreapp3.1;net8.0` to `net472;netcoreapp3.1;net8.0;net8.0`, as recommended by analysis. Note: this recommendation repeats `net8.0`; confirm the desired list before execution.