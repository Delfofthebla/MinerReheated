# Miner Reheated

Source for the [Miner Reheated](MinerReheated/Thunderstore/README.md) Risk of Rain 2 mod.

## Building

Every build copies the mod into the r2modman profile named by `ProfileName` in `Directory.Build.props`. To use another profile, create `Directory.Build.props.user` next to the solution:

```xml
<Project>
  <PropertyGroup>
    <ProfileName>Default</ProfileName>
  </PropertyGroup>
</Project>
```
