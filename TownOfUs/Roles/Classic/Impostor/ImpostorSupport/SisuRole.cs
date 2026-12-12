using AmongUs.GameOptions;
using Il2CppInterop.Runtime.Attributes;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Roles;
using Reactor.Networking.Attributes;
using Reactor.Networking.Rpc;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Options.Roles.Impostor;
using UnityEngine;

namespace TownOfUs.Roles.Impostor;

/// <summary>
/// Impostor Support. Curses a player so that their left and right controls are swapped for a few rounds.
/// </summary>
public sealed class SisuRole(IntPtr cppPtr) : ImpostorRole(cppPtr), ITownOfUsRole, IWikiDiscoverable, IDoomable
{
    public void FixedUpdate()
    {
        if (!Player || Player.Data.Role is not SisuRole || Player.HasDied() || !Player.AmOwner ||
            MeetingHud.Instance || (!HudManager.Instance.UseButton.isActiveAndEnabled &&
                                    !HudManager.Instance.PetButton.isActiveAndEnabled))
        {
            return;
        }

        HudManager.Instance.KillButton.ToggleVisible(OptionGroupSingleton<SisuOptions>.Instance.SisuKill ||
                                                     Player != null && (Player.HasModifierOfType<ICachedRole>() || MiscUtils.ImpAliveCount == 1));
    }

    public DoomableType DoomHintType => DoomableType.Insight;
    public string IdPart => "Sisu";
    public string RoleMedDescriptionLocale => $"TownOfUsMira.Role.{IdPart}.IntroBlurb";

    public Color RoleColor => TownOfUsColors.Impostor;
    public ModdedRoleTeams Team => ModdedRoleTeams.Impostor;
    public RoleAlignment RoleAlignment => RoleAlignment.ImpostorSupport;

    // The icon is borrowed from the Blackmailer until Sisu gets artwork of its own.
    public CustomRoleConfiguration Configuration => new(this)
    {
        IconTmp = TmpSpriteUtils.CreateSpriteAsset(TouRoleIcons.Blackmailer, "TouMira.Role.Impostor.Sisu", 1.45f),
        UseVanillaKillButton = true,
        OptionsScreenshot = TouBanners.ImpostorRoleBanner,
        Icon = TouRoleIcons.Blackmailer
    };

    public string RoleWikiDescription => GetAdvancedDescription();

    public string GetAdvancedDescription()
    {
        return MiraLocaleManager.Get($"TownOfUsMira.Role.{IdPart}.WikiDescription") +
               MiscUtils.AppendOptionsText(GetType());
    }

    [HideFromIl2Cpp]
    public List<AdvancedWikiAbilityDescription> WikiAbilities
    {
        get
        {
            return
            [
                new(MiraLocaleManager.Get($"TownOfUsMira.Role.{IdPart}Curse", "Curse"),
                    MiraLocaleManager.Get("MiraApi.AbilityType.Interaction"),
                    MiraLocaleManager.Get($"TownOfUsMira.Role.{IdPart}Curse.WikiDescription"),
                    TouImpAssets.BlackmailSprite)
            ];
        }
    }

    [MethodRpc((uint)TownOfUsRpc.SisuCurse, LocalHandling = RpcLocalHandling.Before)]
    public static void RpcSisuCurse(PlayerControl source, PlayerControl target)
    {
        if (LobbyBehaviour.Instance)
        {
            MiscUtils.RunAnticheatWarning(source);
            return;
        }

        // Only one curse at a time: a new one replaces the old one.
        foreach (var cursed in PlayerControl.AllPlayerControls.ToArray()
                     .Where(x => x.HasModifier<SisuCurseModifier>(m => m.SisuId == source.PlayerId)))
        {
            cursed.RemoveModifier<SisuCurseModifier>();
        }

        var rounds = (int)OptionGroupSingleton<SisuOptions>.Instance.CurseRounds;
        target.AddModifier(new SisuCurseModifier(source.PlayerId, rounds));
    }
}
