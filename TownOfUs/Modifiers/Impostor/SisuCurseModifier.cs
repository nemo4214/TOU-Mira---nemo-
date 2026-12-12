using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Utilities;
using TownOfUs.Options.Roles.Impostor;
using UnityEngine;

namespace TownOfUs.Modifiers.Impostor;

/// <summary>
/// Sisu's curse. While it is active the cursed player's left and right controls are swapped
/// (see <c>DrunkPhysicsPatch</c>). It ends after a set number of rounds, counted in meetings.
/// </summary>
public sealed class SisuCurseModifier(byte sisuId, int rounds) : BaseModifier
{
    public override string ModifierName => "Sisu Curse";
    public override bool HideOnUi => true;

    public byte SisuId { get; } = sisuId;
    public int RoundsLeft { get; private set; } = Math.Max(1, rounds);

    public override void OnActivate()
    {
        base.OnActivate();

        if (Player.AmOwner)
        {
            Helpers.CreateAndShowNotification(
                $"<b>{MiraLocaleManager.Get("TownOfUsMira.Modifier.SisuCurseNotification")}</b>",
                Color.white, new Vector3(0f, 1f, -20f), spr: TouRoleIcons.Blackmailer);
        }
    }

    public override void OnMeetingStart()
    {
        base.OnMeetingStart();

        RoundsLeft--;
        if (RoundsLeft <= 0)
        {
            RemoveSelf();
        }
    }

    public override void OnDeath(DeathReason reason)
    {
        RemoveSelf();
    }

    public static bool InvertVertical => OptionGroupSingleton<SisuOptions>.Instance.InvertVertical;
}
