# Artificer development
Pre-alpha; not yet playable.

## Windows setup
Install Git, .NET SDK 9 or 10, and MegaDot (https://megadot.megacrit.com). Subscribe to BaseLib on Steam Workshop (item 3737335127). Clone this repository. From its root run:

```powershell
dotnet new install Alchyr.Sts2.Templates
dotnet new alchyrsts2charmod --ModAuthor Ryan -n Artificer -o Artificer
```
Set GodotPath in generated Directory.Build.props to the MegaDot executable. Set Sts2Path if Steam installation is not detected. Generate character and ancient localization, then publish per https://github.com/Alchyr/ModTemplate-StS2/wiki/Setup. Do not commit proprietary game assemblies.

## v0.1 acceptance criteria
72 HP, 3 energy, 4 Strike, 4 Defend, Salvage and Deploy Turret. Portable Workshop grants 3 Components each combat. Turret costs 3 Components and deals 3 damage at the start of subsequent turns. Combat state resets each fight. The standalone core is not yet wired into the game.
