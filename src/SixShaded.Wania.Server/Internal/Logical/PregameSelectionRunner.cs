namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData.Pregame;
using Shared.MessageData;
using Shared.GameConfig;

internal class PregameSelectionRunner
{
    public IOption<KeyValuePair<EPlayerSide, ERequiredSelection>> PendingSelection { get; private set; }
    public IReadOnlyList<EProgressionNode> MadeSelections => _madeSelections;

    private readonly List<EProgressionNode> _madeSelections;
    private readonly WaniaConfig _config;

    public PregameSelectionRunner(WaniaConfig config)
    {
        _config = config;
        _madeSelections = new();
        PendingSelection = new None<KeyValuePair<EPlayerSide, ERequiredSelection>>();
    }

    public abstract record EProgressionNode
    {
        public ESelectionPhase SelectionPhase { get; init; }
        public required int Count { get; init; }
        public sealed record PlayerSelected : EProgressionNode
        {
            public required EPlayerSide Player { get; init; }
            public required ERequiredSelection Requirement { get; init; }
            public required EMadeSelection Selection { get; init; }
        }

        public sealed record Randomized : EProgressionNode;
    }
    public abstract record EPregameAction
    {
        public sealed record AnnounceBans : EPregameAction
        {
            public required KeyValuePair<EPlayerSide, int[]>[] AbilityBans { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] PassiveBans { get; init; }
        }

        public sealed record AnnounceDraftBatch : EPregameAction
        {
            public required EMadeSelection.Draft Selection { get; init; }
        }

        public sealed record AnnouncePicks : EPregameAction
        {
            public required KeyValuePair<EPlayerSide, int[]>[] AbilityPicks { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] PassivePicks { get; init; }
        }

        public sealed record Finished : EPregameAction;

        public sealed record RequireNextSelection : EPregameAction
        {
            public required ERequiredSelection RequiredSelection { get; init; }
        }

        public sealed record AnnounceRandomizedSelection : EPregameAction
        {
            public required ESelectionPhase SelectionPhase { get; init; }
            public required int Count { get; init; }
        }
    }

    public EPregameAction[] GetNextActions() => throw new NotImplementedException();

    /// <summary>
    /// Assumes selection was validated via ValidateSelection(). <br></br>
    /// <i>Will break things/throw ungracefully if an invalid selection is given.</i>
    /// </summary>
    /// <param name="selection"></param>
    /// <param name="player"></param>
    /// <returns></returns>
    public void DoSelection(EMadeSelection selection, EPlayerSide player)
    {
        var fulfilledReq = PendingSelection.Unwrap().Value;
        var fulfilledReqPhase = fulfilledReq.SelectionPhase;
        _madeSelections.Add(new EProgressionNode.PlayerSelected()
        {
            Player = player,
            Requirement = fulfilledReq,
            SelectionPhase = fulfilledReqPhase,
            Selection = selection,
            Count = selection.Selections.Length,
        });
        // cheugy ass logic here.
        // checks if the sum of the selections made for this phase adds up to (requiredCountForPhase * players).
        bool moveToNextPhase =
            (GetSelectionCountForPhase(fulfilledReqPhase) * LogicalServer.PLAYER_SIDES.Count) <=
            _madeSelections.Backwards()
                .Until(x => x.SelectionPhase != fulfilledReqPhase)
                .Sum(x => x.Count);
        if (!moveToNextPhase) return;


    }

    /// <summary>
    /// Supports backward movement too ig.
    /// </summary>
    private void MoveToPhaseAfter(ESelectionPhase phase)
    {
        // only for backwards support:
        foreach (var node in _madeSelections.Backwards())
        {
            if (node.SelectionPhase == phase) break;
            _madeSelections.RemoveAt(_madeSelections.Count - 1);
        }
    }

    private void MoveToFirstPhase()
    {
        _madeSelections.Clear();
        PendingSelection = new(LogicalServer.PLAYER_SIDES[0], new)
    }

    private ERequiredSelection GetFirstRequiredSelectionForPhase(ESelectionPhase phase)
    {
        return phase switch
        {
            ESelectionPhase.PassiveBanning => _config.PassiveBanning switch
            {

            }
        }
    }
    private int GetSelectionCountForPhase(ESelectionPhase phase) => phase switch
    {
        ESelectionPhase.PassiveBanning => _config.PassiveBanning.Count ?? _config.PassivePool.Passives.Count,
        ESelectionPhase.AbilityBanning => _config.AbilityBanning.Count ?? _config.AbilityPool.Abilities.Count,
        ESelectionPhase.PassivePicking => _config.PassivePicking.Count ?? _config.PassivePool.Passives.Count,
        ESelectionPhase.AbilityPicking => _config.AbilityPicking.Count ?? _config.AbilityPool.Abilities.Count,
        _ => throw new NotSupportedException()
    };
    public IResult<NoVal, Shared.Messages.IServerResponse> ValidateSelection(EMadeSelection selection, EPlayerSide player) => throw new NotImplementedException();
}