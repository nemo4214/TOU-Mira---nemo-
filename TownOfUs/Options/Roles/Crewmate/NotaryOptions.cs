using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Crewmate;

namespace TownOfUs.Options.Roles.Crewmate;

public sealed class NotaryOptions : AbstractRoleOptionGroup<NotaryRole>
{
    public override string GroupName => MiraLocaleManager.Get("TownOfUsMira.Role.Notary", "Notary");

    [ModdedNumberOption("TouOptionNotaryEscortCooldown", 1f, 60f, 1f, MiraNumberSuffixes.Seconds)]
    public float EscortCooldown { get; set; } = 10f;

    [ModdedNumberOption("TouOptionNotaryRoundsBetweenUses", 1f, 5f, 1f, MiraNumberSuffixes.None, "0")]
    public float RoundsBetweenUses { get; set; } = 2f;

    [ModdedNumberOption("TouOptionNotarySecondsTogether", 5f, 60f, 1f, MiraNumberSuffixes.Seconds)]
    public float SecondsTogether { get; set; } = 20f;

    [ModdedNumberOption("TouOptionNotaryRange", 1f, 5f, 0.25f, MiraNumberSuffixes.None, "0.00")]
    public float Range { get; set; } = 2f;
}
