using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Options.Roles.Impostor;
using TownOfUs.Roles.Impostor;
using UnityEngine;

namespace TownOfUs.Buttons.Impostor;

public sealed class SisuCurseButton : TownOfUsRoleButton<SisuRole, PlayerControl>
{
    public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.SisuCurse", "Curse");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<SisuOptions>.Instance.CurseCooldown + MapCooldown, 1f, 120f);
    public override int MaxUses => (int)OptionGroupSingleton<SisuOptions>.Instance.MaxCurses;
    public override bool ZeroIsInfinite => false;

    // The icon is borrowed from the Blackmailer until Sisu gets artwork of its own.
    public override LoadableAsset<Sprite> Sprite => TouImpAssets.BlackmailSprite;

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        SisuRole.RpcSisuCurse(PlayerControl.LocalPlayer, Target);
    }

    public override PlayerControl? GetTarget()
    {
        // Never on impostors, and never on someone who is already cursed.
        return PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance, false,
            player => !player.IsImpostorAligned() && !player.HasModifier<SisuCurseModifier>());
    }
}
