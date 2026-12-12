using HarmonyLib;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Game.Universal;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Modifiers.Other;

namespace TownOfUs.Patches.Modifiers;

[HarmonyPatch]
public static class DrunkPhysicsPatch
{
    private static Func<RoleblockedModifier, bool> RoleblockPredicate { get; } =
        rbMod => rbMod.InvertControls;
    [HarmonyPatch(typeof(PlayerPhysics), nameof(PlayerPhysics.FixedUpdate))]
    [HarmonyPostfix]
    public static void FixedUpdatePostfix(PlayerPhysics __instance)
    {
        var player = __instance.myPlayer;
        if (!__instance.AmOwner || !GameData.Instance || !player.CanMove || player.Data.IsDead)
        {
            return;
        }

        if (player.HasModifier(RoleblockPredicate) || player.HasModifier<DrunkModifier>())
        {
            __instance.body.velocity *= -1;
        }

        // Sisu's curse swaps left and right (and up and down too, if the host turned that on).
        if (player.HasModifier<SisuCurseModifier>())
        {
            var velocity = __instance.body.velocity;
            velocity.x *= -1;
            if (SisuCurseModifier.InvertVertical)
            {
                velocity.y *= -1;
            }

            __instance.body.velocity = velocity;
        }
    }
}