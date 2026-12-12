using AmongUs.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Game.Crewmate;
using TownOfUs.Modifiers.Game.Impostor;
using TownOfUs.Modifiers.Game.Universal;
using TownOfUs.Roles.Crewmate;
using TownOfUs.Roles.Impostor;
using TownOfUs.Roles.Neutral;

namespace TownOfUs.Utilities;

/// <summary>
/// One central place that switches off roles and modifiers.
/// Disabled content is never assigned to a player, but its code stays in the project so that
/// everything which references it still compiles. To bring something back, remove it from the lists below.
/// </summary>
public static class DisabledContent
{
    /// <summary>
    /// Vanilla roles that must never be assigned: Phantom, Guardian Angel and Tracker.
    /// </summary>
    public static bool IsVanillaRoleDisabled(RoleTypes role)
    {
        return role is RoleTypes.Phantom or RoleTypes.GuardianAngel or RoleTypes.Tracker;
    }

    /// <summary>
    /// Mod roles that must never be assigned.
    /// </summary>
    public static bool IsRoleDisabled(RoleBehaviour? role)
    {
        if (role == null)
        {
            return false;
        }

        return role is
            // Crewmate
            AltruistRole or HaunterRole or MediumRole or SeerRole or SnitchRole or DeputyRole or HunterRole
            or JailorRole or MysticRole or TransporterRole
            // Neutral (Spectre is the "Phantom" that returns after death)
            or SpectreRole or JesterRole or SurvivorRole or ArsonistRole or MercenaryRole
            // Impostor
            or SwooperRole or EclipsalRole or GrenadierRole or HypnotistRole or JanitorRole or EscapistRole;
    }

    /// <summary>
    /// Modifiers that must never be assigned.
    /// </summary>
    public static bool IsModifierDisabled(BaseModifier? modifier)
    {
        if (modifier == null)
        {
            return false;
        }

        return modifier is
            ShyModifier or ButtonBarryModifier or DisperserModifier or GiantModifier or MiniModifier
            or ImmovableModifier or CelebrityModifier or RadarModifier or SleuthModifier;
    }
}
