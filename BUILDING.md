# Miner Reheated

## Building (Asset Bundle)

Open up the MinerReheated unity Project folder in unity, and then navigate to the `Assets\Build` directory and execute the `Build Asset Bundle` script, then rebuild the main C# solution.

## Building (Main C# Solution)

Every build copies the mod into the r2modman profile named by `ProfileName` in `Directory.Build.props`. To use another profile, create `Directory.Build.props.user` next to the solution:

```xml
<Project>
  <PropertyGroup>
    <ProfileName>Default</ProfileName>
  </PropertyGroup>
</Project>
```
