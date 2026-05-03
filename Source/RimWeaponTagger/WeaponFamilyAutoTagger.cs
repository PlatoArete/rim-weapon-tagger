using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RimWeaponTagger
{
    // StaticConstructorOnStartup asks RimWorld to run this class once during startup,
    // after defs have loaded. That makes it a convenient place to inspect every
    // loaded weapon, including weapons added by other mods.
    [StaticConstructorOnStartup]
    public static class WeaponFamilyAutoTagger
    {
        static WeaponFamilyAutoTagger()
        {
            int tagged = 0;
            int unknown = 0;

            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                // We only care about melee weapons for this prototype. Ranged weapons
                // have a different set of useful categories and should be handled
                // separately if this grows into a broader weapon classifier.
                if (!def.IsMeleeWeapon)
                {
                    continue;
                }

                // If another patch or XML def already added our display comp, leave it
                // alone. This avoids duplicate "Weapon family" rows in the info card.
                CompProperties_WeaponFamily existing = def.GetCompProperties<CompProperties_WeaponFamily>();
                if (existing != null)
                {
                    continue;
                }

                // Manual DefModExtension data wins over the heuristic. That gives mod
                // authors or compatibility patches a clean way to correct edge cases.
                WeaponFamilyExtension extension = def.GetModExtension<WeaponFamilyExtension>();
                WeaponFamily family = extension?.family ?? GuessFamily(def);
                string source = extension != null ? "manual DefModExtension" : "heuristic";

                // Unknown weapons are deliberately not tagged. Logging them makes it
                // easy to find examples that need new keywords or manual XML patches.
                if (family == WeaponFamily.Unknown)
                {
                    unknown++;
                    Log.Message("[RimWeaponTagger] Unclassified melee weapon: " + def.defName + " (" + def.label + ")");
                    continue;
                }

                if (def.comps == null)
                {
                    def.comps = new List<CompProperties>();
                }

                // Adding a CompProperties object to the ThingDef is enough for RimWorld
                // to call its SpecialDisplayStats method when building the info card.
                // No Harmony patch is needed for this display-only prototype.
                def.comps.Add(new CompProperties_WeaponFamily
                {
                    family = family,
                    source = source
                });

                tagged++;
                Log.Message("[RimWeaponTagger] Tagged " + def.defName + " as " + family + " via " + source + ".");
            }

            Log.Message("[RimWeaponTagger] Weapon tagging complete. Tagged " + tagged + " melee weapons; " + unknown + " unclassified.");
        }

        private static WeaponFamily GuessFamily(ThingDef def)
        {
            // Name matching is intentionally checked before stat heuristics. A uranium
            // knife is still a knife, and a light-material sword is still a sword.
            string text = ((def.defName ?? string.Empty) + " " + (def.label ?? string.Empty)).ToLowerInvariant();

            // These keyword lists are a simple first pass. They are easy to explain and
            // easy to expand, but they are not exhaustive across every weapon mod.
            if (HasAny(text, "knife", "dagger", "shiv", "scalpel", "stiletto"))
            {
                return WeaponFamily.ShortBlade;
            }

            if (HasAny(text, "longsword", "sword", "gladius", "monosword", "plasmasword"))
            {
                return WeaponFamily.LongBlade;
            }

            if (HasAny(text, "mace", "club", "hammer", "warhammer", "zeushammer"))
            {
                return WeaponFamily.Blunt;
            }

            if (HasAny(text, "spear", "ikwa", "pike", "halberd", "glaive", "lance"))
            {
                return WeaponFamily.Polearm;
            }

            if (HasAny(text, "axe", "hatchet"))
            {
                return WeaponFamily.Axe;
            }

            // If the name did not tell us enough, fall back to vanilla tool capacities
            // and abstract mass. Abstract mass is based on the def/stuff request rather
            // than one specific spawned item's material-adjusted final mass.
            bool hasCut = HasToolCapacity(def, "Cut");
            bool hasStab = HasToolCapacity(def, "Stab");
            bool hasBlunt = HasToolCapacity(def, "Blunt");
            bool hasPoke = HasToolCapacity(def, "Poke");
            float baseMass = def.GetStatValueAbstract(StatDefOf.Mass);

            if ((hasCut || hasStab) && baseMass <= 0.8f)
            {
                return WeaponFamily.ShortBlade;
            }

            if ((hasCut || hasStab) && baseMass >= 1.2f)
            {
                return WeaponFamily.LongBlade;
            }

            if (hasBlunt && !hasCut && !hasStab)
            {
                return WeaponFamily.Blunt;
            }

            if (hasPoke && hasStab && baseMass >= 1f)
            {
                return WeaponFamily.Polearm;
            }

            return WeaponFamily.Unknown;
        }

        private static bool HasToolCapacity(ThingDef def, string capacityDefName)
        {
            // Tool capacities describe how a melee weapon attacks: Cut, Stab, Blunt,
            // Poke, or modded equivalents. This exact-name check intentionally catches
            // vanilla capacities only; custom capacities may need keyword support.
            return def.tools != null &&
                   def.tools.Any(tool => tool.capacities != null &&
                                         tool.capacities.Any(capacity => capacity.defName == capacityDefName));
        }

        private static bool HasAny(string text, params string[] needles)
        {
            // Use ordinal case-insensitive matching so this behaves predictably across
            // cultures and works on both defNames and translated labels.
            return needles.Any(needle => text.IndexOf(needle, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }
}
