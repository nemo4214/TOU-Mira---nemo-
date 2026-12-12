using MiraAPI.GameOptions;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TownOfUs.Buttons.Crewmate;

public sealed class NotaryEscortButton : TownOfUsRoleButton<NotaryRole, PlayerControl>
{
    private readonly RoundGate _roundGate = new();

    public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.NotaryEscort", "Escort");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => NotaryRole.NotaryColor;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<NotaryOptions>.Instance.EscortCooldown + MapCooldown, 1f, 120f);
    public override int MaxUses => 0;
    public override bool ZeroIsInfinite => true;

    // The icon is borrowed from the Oracle's Confess button until the Notary gets artwork of its own.
    public override LoadableAsset<Sprite> Sprite => TouCrewAssets.ConfessSprite;

    public override bool CanUse()
    {
        return base.CanUse() && _roundGate.IsOpen((int)OptionGroupSingleton<NotaryOptions>.Instance.RoundsBetweenUses);
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            return;
        }

        PlayerControl.LocalPlayer.GetRole<NotaryRole>()?.SetCompanion(Target);
        _roundGate.MarkUsed();
    }

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance);
    }
}
