# .NET 9.0 Upgrade Plan

## Execution Steps

Execute steps below sequentially one by one in the order they are listed.

1. Validate that an .NET 9.0 SDK required for this upgrade is installed on the machine and if not, help to get it installed.
2. Ensure that the SDK version specified in global.json files is compatible with the .NET 9.0 upgrade.
3. Upgrade WinFormsUI\WinFormsUI.csproj
4. Upgrade WinFormsUI\ThemeVS2015.csproj
5. Upgrade WinFormsUI\ThemeVS2013.csproj
6. Upgrade WinFormsUI\ThemeVS2012.csproj
7. Upgrade WinFormsUI\ThemeVS2005.csproj
8. Upgrade WinFormsUI\ThemeVS2003.csproj
9. Upgrade WinFormsUI\ThemeVS2005Multithreading.csproj
10. Upgrade DockSample\DockSample.csproj

## Settings

This section contains settings and data used by execution steps.

### Excluded projects

Table below contains projects that do belong to the dependency graph for selected projects and should not be included in the upgrade.

| Project name                                   | Description                 |
|:-----------------------------------------------|:---------------------------:|

### Aggregate NuGet packages modifications across all projects

NuGet packages used across all selected projects or their dependencies that need version update in projects that reference them.

| Package Name                        | Current Version | New Version | Description                         |
|:------------------------------------|:---------------:|:-----------:|:------------------------------------|

### Project upgrade details
This section contains details about each project upgrade and modifications that need to be done in the project.

#### WinFormsUI\\WinFormsUI.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net40;net35` to `netcoreapp3.1;net40;net35;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### WinFormsUI\\ThemeVS2015.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net35;net40` to `netcoreapp3.1;net35;net40;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### WinFormsUI\\ThemeVS2013.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net35;net40` to `netcoreapp3.1;net35;net40;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### WinFormsUI\\ThemeVS2012.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net35;net40` to `netcoreapp3.1;net35;net40;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### WinFormsUI\\ThemeVS2005.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net35;net40` to `netcoreapp3.1;net35;net40;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### WinFormsUI\\ThemeVS2003.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net35;net40` to `netcoreapp3.1;net35;net40;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### WinFormsUI\\ThemeVS2005Multithreading.csproj modifications

Project properties changes:
  - Target frameworks should be changed from `netcoreapp3.1;net35;net40` to `netcoreapp3.1;net35;net40;net9.0`

NuGet packages changes:
  - <none>

Other changes:
  - <none>

#### DockSample\\DockSample.csproj modifications

Project properties changes:
  - Target framework should be changed from `.NETFramework,Version=v4.8` to `net9.0-windows`

NuGet packages changes:
  - <none>

Other changes:
  - Project file must be converted to SDK-style (ruleId Project.0001)
