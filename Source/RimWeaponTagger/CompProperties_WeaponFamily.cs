using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimWeaponTagger
{
    // This comp property stores the classification and contributes one row to the
    // standard RimWorld info card. It is added to weapon defs by WeaponFamilyAutoTagger.
    public sealed class CompProperties_WeaponFamily : CompProperties
    {
        // The guessed or manually assigned family shown in the info card.
        public WeaponFamily family = WeaponFamily.Unknown;

        // A small note explaining where the tag came from: heuristic or manual XML.
        public string source = "unknown";

        public CompProperties_WeaponFamily()
        {
            // RimWorld expects a CompProperties instance to point at its runtime comp.
            // The comp itself does not need behavior; the properties do the display work.
            compClass = typeof(CompWeaponFamily);
        }

        public override IEnumerable<StatDrawEntry> SpecialDisplayStats(StatRequest req)
        {
            // Unknown is hidden rather than displayed, because an "Unknown" row is less
            // useful than a log entry naming the unclassified weapon.
            if (family == WeaponFamily.Unknown)
            {
                yield break;
            }

            string explanation =
                "The weapon family inferred by Rim Weapon Tagger. This is intended for ability gating and quick inspection; XML/manual classifications should override heuristic classifications.";

            yield return new StatDrawEntry(
                StatCategoryDefOf.Weapon_Melee,
                "Weapon family",
                LabelFor(family),
                explanation + "\n\nSource: " + source,
                5400);
        }

        private static string LabelFor(WeaponFamily family)
        {
            // Keep display text separate from enum names so the code can use compact
            // identifiers while the info card uses player-friendly labels.
            switch (family)
            {
                case WeaponFamily.ShortBlade:
                    return "Short blade";
                case WeaponFamily.LongBlade:
                    return "Long blade";
                case WeaponFamily.Blunt:
                    return "Blunt";
                case WeaponFamily.Polearm:
                    return "Polearm";
                case WeaponFamily.Axe:
                    return "Axe";
                case WeaponFamily.Tool:
                    return "Tool";
                default:
                    return "Unknown";
            }
        }
    }
}
