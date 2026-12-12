using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Impostor;

namespace TownOfUs.Options.Roles.Impostor;

public sealed class SisuOptions : AbstractRoleOptionGroup<SisuRole>
{
    public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.Sisu", "Sisu");

    [ModdedNumberOption("TouOptionSisuCurseCooldown", 10f, 120f, 5f, MiraNumberSuffixes.Seconds)]
    public float CurseCooldown { get; set; } = 40f;

    [ModdedNumberOption("TouOptionSisuMaxCurses", 1f, 15f, 1f, MiraNumberSuffixes.None, "0")]
    public float MaxCurses { get; set; } = 3f;

    [ModdedNumberOption("TouOptionSisuCurseRounds", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float CurseRounds { get; set; } = 2f;

    [ModdedToggleOption("TouOptionSisuInvertVertical")]
    public bool InvertVertical { get; set; } = false;

    [ModdedToggleOption("TouOptionSisuCanKillWithTeammate")]
    public bool SisuKill { get; set; } = true;
}
