using Verse;

namespace RimWeaponTagger
{
    // Optional XML override. Add this to a ThingDef when a weapon should be assigned
    // explicitly instead of relying on the automatic heuristic.
    public sealed class WeaponFamilyExtension : DefModExtension
    {
        public WeaponFamily family = WeaponFamily.Unknown;
    }
}
