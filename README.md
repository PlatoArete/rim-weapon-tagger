# Rim Weapon Tagger

Small RimWorld experiment that classifies melee weapons into broad weapon families and displays the inferred family on weapon info cards.

Manual XML classifications can be added with `RimWeaponTagger.WeaponFamilyExtension`; those win over heuristics.

## What It Does

At startup, the mod scans every loaded `ThingDef` in `DefDatabase<ThingDef>.AllDefsListForReading`.

For each def, it checks:

1. Is this a melee weapon?
2. Has it already been given a `CompProperties_WeaponFamily`?
3. Does it have a manual `WeaponFamilyExtension`?
4. If not, can the heuristic infer a family from the weapon name, tool capacities, and abstract mass?

If a family is found, the mod adds a small comp property to the weapon def. RimWorld already asks comp properties for `SpecialDisplayStats`, so the weapon info card gets a new row:

```text
Weapon family    Short blade
```

The tooltip/report text also shows whether the tag came from a manual XML extension or from the heuristic.

## Tagging Order

Manual XML wins first. This is the intended way to correct edge cases or support specific mods.

After that, the heuristic checks def name and label keywords:

```text
knife, dagger, shiv, scalpel, stiletto -> ShortBlade
longsword, sword, gladius, monosword, plasmasword -> LongBlade
mace, club, hammer, warhammer, zeushammer -> Blunt
spear, ikwa, pike, halberd, glaive, lance -> Polearm
axe, hatchet -> Axe
```

If name matching fails, it falls back to vanilla tool capacities and abstract mass:

```text
Cut/Stab + mass <= 0.8 kg -> ShortBlade
Cut/Stab + mass >= 1.2 kg -> LongBlade
Blunt only -> Blunt
Poke + Stab + mass >= 1.0 kg -> Polearm
```

The mass value uses `GetStatValueAbstract(StatDefOf.Mass)`, not a spawned item instance. This avoids classifying a uranium knife as a different weapon family just because the material is heavy.

## Why Some Weapons Miss

Some mods use custom names or custom tool capacities. For example, a weapon named `WNA_Saber` with a custom capacity like `WNA_DemoCut` can miss because:

- `saber` is not currently in the long-blade keyword list.
- `WNA_DemoCut` is not exactly vanilla `Cut`.

Those are good examples for either expanding the keyword list or adding a manual XML override.

## Manual Override Example

Add a `DefModExtension` to a weapon def or patch one in:

```xml
<modExtensions>
  <li Class="RimWeaponTagger.WeaponFamilyExtension">
    <family>LongBlade</family>
  </li>
</modExtensions>
```

Supported values are:

```text
Unknown
ShortBlade
LongBlade
Blunt
Polearm
Axe
Tool
```

## Limitations

This is a demonstration mod, not a complete weapon taxonomy.

- It does not patch vanilla `weaponTags`, because those are used by pawn and loot generation.
- It does not infer weapon size from textures or draw size.
- It only classifies melee weapons.
- It deliberately logs unclassified melee weapons so compatibility gaps are visible.
