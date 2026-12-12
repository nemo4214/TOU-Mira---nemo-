using TownOfUs.Modules.Components;

namespace TownOfUs.Utilities;

/// <summary>
/// Lets an ability be used only once every N rounds.
/// With a gap of 2 the ability works in round 1, is locked in round 2, works again in round 3, and so on.
/// </summary>
public sealed class RoundGate
{
    private int _lastUsedRound = int.MinValue;

    /// <param name="roundsBetweenUses">1 means every round (no restriction), 2 means every other round.</param>
    public bool IsOpen(int roundsBetweenUses)
    {
        if (roundsBetweenUses <= 1 || TutorialManager.InstanceExists)
        {
            return true;
        }

        var current = HudManagerHelper.Instance.CurrentRound;

        // The round counter starts again at 1 in a new game, so a "future" round means old data.
        if (_lastUsedRound > current)
        {
            _lastUsedRound = int.MinValue;
        }

        return _lastUsedRound == int.MinValue || current - _lastUsedRound >= roundsBetweenUses;
    }

    public void MarkUsed()
    {
        _lastUsedRound = HudManagerHelper.Instance.CurrentRound;
    }

    public void Reset()
    {
        _lastUsedRound = int.MinValue;
    }
}
