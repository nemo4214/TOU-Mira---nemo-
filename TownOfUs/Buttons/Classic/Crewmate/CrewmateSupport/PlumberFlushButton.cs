using MiraAPI.GameOptions;
using MiraAPI.Hud;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;

namespace TownOfUs.Buttons.Crewmate;

public sealed class PlumberFlushButton : TownOfUsVentRoleButton<PlumberRole>, ILegacyCapable
{
    public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.PlumberFlush", "Flush");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override Color TextOutlineColor => TownOfUsColors.Plumber;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<PlumberOptions>.Instance.FlushCooldown + MapCooldown, 5f, 120f);
    public override float EffectDuration => PlayerControl.AllPlayerControls.Any(x => x.inVent) ? OptionGroupSingleton<PlumberOptions>.Instance.FlushDuration : 0.001f;
    public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyCrewAssets.FlushSprite : TouCrewAssets.FlushSprite;

    /// <summary>Shared by Flush and Block, so the Plumber gets one use of either every N rounds.</summary>
    public static readonly RoundGate SharedRoundGate = new();

    public override bool CanUse()
    {
        return base.CanUse() && SharedRoundGate.IsOpen((int)OptionGroupSingleton<PlumberOptions>.Instance.RoundsBetweenUses);
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            Error($"{Name}: Target is null");
            return;
        }

        PlumberRole.RpcPlumberFlush(PlayerControl.LocalPlayer);
        SharedRoundGate.MarkUsed();

        var block = CustomButtonSingleton<PlumberBlockButton>.Instance;

        block?.SetTimer(block.Cooldown);
    }
}