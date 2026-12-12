using HarmonyLib;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using TownOfUs.Modifiers.Crewmate;
using TownOfUs.Options.Roles.Crewmate;
using TownOfUs.Roles.Crewmate;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TownOfUs.Buttons.Crewmate;

public sealed class OracleConfessButton : TownOfUsRoleButton<OracleRole, PlayerControl>, ILegacyCapable
{
    public override string Name => MiraLocaleManager.Get("TownOfUsMira.Role.OracleConfess", "Confess");
    public override Color TextOutlineColor => TownOfUsColors.Oracle;
    public override BaseKeybind Keybind => Keybinds.PrimaryAction;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<OracleOptions>.Instance.ConfessCooldown + MapCooldown, 5f, 120f);
    public override LoadableAsset<Sprite> Sprite => LegacyAssets.IsLegacy ? LegacyCrewAssets.ConfessSprite : TouCrewAssets.ConfessSprite;

    private readonly RoundGate _roundGate = new();

    public override bool CanUse()
    {
        return base.CanUse() && _roundGate.IsOpen((int)OptionGroupSingleton<OracleOptions>.Instance.RoundsBetweenUses);
    }

    public override PlayerControl? GetTarget()
    {
        return PlayerControl.LocalPlayer.GetClosestLivingPlayer(true, Distance,
            predicate: x => !x.HasModifier<OracleConfessModifier>());
    }

    protected override void OnClick()
    {
        if (Target == null)
        {
            Error($"{Name}: Target is null");
            return;
        }

        var players = ModifierUtils.GetPlayersWithModifier<OracleConfessModifier>(x => x.Oracle.AmOwner);
        players.Do(x => x.RpcRemoveModifier<OracleConfessModifier>());

        var faction = ChooseRevealedFaction(Target);

        Target.RpcAddModifier<OracleConfessModifier>(PlayerControl.LocalPlayer, faction);
        _roundGate.MarkUsed();
    }

    private static int ChooseRevealedFaction(PlayerControl target)
    {
        var faction = 1;

        var num = Random.RandomRangeInt(1, 101);

        var options = OptionGroupSingleton<OracleOptions>.Instance;

        if (num <= options.RevealAccuracyPercentage)
        {
            if (target.IsCrewmate())
            {
                faction = 0;
            }
            else if (target.IsImpostor())
            {
                faction = 2;
            }
        }
        else
        {
            var num2 = Random.RandomRangeInt(0, 2);

            if (target.IsImpostor())
            {
                faction = num2;
            }
            else if (target.IsCrewmate())
            {
                faction = num2 + 1;
            }
            else if (num2 == 1)
            {
                faction = 2;
            }
            else
            {
                faction = 0;
            }
        }

        return faction;
    }
}