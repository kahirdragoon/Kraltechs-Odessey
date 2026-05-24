# CLAUDE.md

This file provides guidance to Claude Code when working with code in this repository.

Read About/About.xml to get a description of the mod.

DO NOT GUESS, ASK IF UNSURE

## Project Overview

**Kraltechs Odyssey** is a RimWorld 1.6 mod by kahirdragoon.
Package ID: `kahirdragoon.kraltechsodyssey`
Def prefix: `KROD_`

## Build & Development

**Build**: `dotnet build` from `Source/KraltechsOdyssey/`
**Output DLL**: `1.6/Assemblies/KraltechsOdyssey.dll`

There are no automated tests — verification is done by loading the mod in-game.
Register debug actions in a `DebugActions_KROD.cs` file; they appear in the dev mode menu.

Always check if something can be done with vanilla mechanics before writing custom C# code. Prefer XML-only solutions when possible.

Performance is important. Cache when it makes sense. Be very careful with everything that executes per tick.

BUILD the DLL at the end of every task to verify there are no compile errors.

## Source Lookup Paths

- RimWorld decompiled source: `d:\Rimworld Modding\Rimworld Source`
- Kraltech Industries (dependency): `e:\SteamLibrary\steamapps\workshop\content\294100\3625664332`

## Dependencies & Def Origins

- `KRODDefOf` references `PawnKindDef`s and `ThingDef`s (turrets, mechs) defined in **Kraltech Industries** — do not redefine them here.
- Odyssey DLC types patched: `GenStep_OrbitalMechhive`, `ScenPart_PursuingMechanoids`, `RoomContents_Stabilizer`, `CompMechhiveAssembler`, `SketchResolver_MechhiveGuardOutpost`.

## Established Patterns

- Modify private static vanilla fields at startup via `AccessTools.Field(...).SetValue(null, ...)` in the `Mod` constructor (see `KraltechsOdysseyMod.cs`).
- Custom `SketchResolver` subclasses extend vanilla Odyssey resolvers; check XML defs for the `<resolverClass>` hookup.

## XML Conventions

- All mod-specific def names use the `KROD_` prefix (e.g. `KROD_MyThing`).
- Patches go in `Patches/`; use `<mods>` guards for optional mod compatibility.
- Conditional content goes in `Mods/<ModName>/` folders loaded via `LoadFolders.xml`.

## C# Conventions

- Use C# latest features (`LangVersion latest` is set in the .csproj).
- Target framework is `net481` (Mono/.NET 4.8) — .NET 5+ runtime APIs are unavailable.
- Static def references go in `DefOf.cs` using the `[DefOf]` attribute.
