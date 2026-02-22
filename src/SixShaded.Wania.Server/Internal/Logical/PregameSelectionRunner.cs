namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData.Pregame;
using Shared.MessageData;
using Shared.GameConfig;

/// <summary>
/// Kinda shitty API design but it's internal whatever.
/// </summary>
internal class PregameSelectionRunner
{
    public IOption<IResult<PendingSelection, EAcknowledgable>> NextSelection { get; private set; }
    public IReadOnlyList<IResult<ConfirmedSelection, EAcknowledgable>> Progression => _progression;

    private IOption<EAcknowledgable.AnnounceBans> _banAnnouncement;
    private readonly List<IResult<ConfirmedSelection, EAcknowledgable>> _progression;
    private readonly WaniaConfig _config;

    public PregameSelectionRunner(WaniaConfig config)
    {
        _config = config;
        _progression = new();
        NextSelection = new None<IResult<PendingSelection, EAcknowledgable>>();
        _banAnnouncement = new None<EAcknowledgable.AnnounceBans>();
    }

    public enum EAutoSelectionType
    {
        Randomized,
    }

    public abstract record EAcknowledgable
    {
        public sealed record AutoSelected : EAcknowledgable
        {
            public required ESelectionPhase SelectionPhase { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] Selections { get; init; }
            public EAutoSelectionType SelectionType { get; init; }
        }
        public sealed record AnnounceBans : EAcknowledgable
        {
            public required KeyValuePair<EPlayerSide, int[]>[] AbilityBans { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] PassiveBans { get; init; }
        }
        public sealed record AnnouncePicks : EAcknowledgable
        {
            public required KeyValuePair<EPlayerSide, int[]>[] AbilityPicks { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] PassivePicks { get; init; }
        }
    }
    public record PendingSelection
    {
        public required EPlayerSide Player { get; init; }
        public required ERequiredSelection Requirement { get; init; }
    }
    public record ConfirmedSelection
    {
        public required EPlayerSide Player { get; init; }
        public required ERequiredSelection Requirement { get; init; }
        public required EMadeSelection Selection { get; init; }
    }


    /// <summary>
    /// Assumes selection was validated via ValidateSelection(). <br></br>
    /// <i>Will break things/throw ungracefully if an invalid selection is given.</i> <br></br>
    /// </summary>
    /// <param name="selection"></param>
    /// <param name="player"></param>
    /// <returns></returns>
    public bool DoSelection(EMadeSelection selection, EPlayerSide player)
    {
        if (!(NextSelection.Check(out var v) && v.CheckOk(out var pending))) return false;
        var fulfilledReq = pending.Requirement;
        var fulfilledReqPhase = fulfilledReq.SelectionPhase;
        _progression.Add(new ConfirmedSelection()
        {
            Player = player,
            Requirement = fulfilledReq,
            Selection = selection,
        }.AsOk(Hint<EAcknowledgable>.HINT));

        MoveToNextAction();
        return true;
    }

    public bool AcknowledgePendingAction()
    {
        if (!(NextSelection.Check(out var v) && v.IsErr())) return false;
        MoveToNextAction();
        return false;
    }

    private void MoveToNextAction()
    {

    }

    // DEV: this whole thing kinda sucks, written while hungry and medicated.
    private IResult<PendingSelection, EAcknowledgable.AutoSelected> GetFirstPendingSelectionForPhase(ESelectionPhase phase)
    {
        var selectMethod = _config.GetSelectMethodByPhase(phase);
        return selectMethod switch
        {
            EPoolSelectMethod.Randomized =>
                new EAcknowledgable.AutoSelected()
                {
                    Selections =
                        LogicalServer.PLAYER_SIDES.Map(player => new KeyValuePair<EPlayerSide, int[]>(player, GenerateRandomSelection(GetPoolCountForPhase(phase), GetSelectionCountForPhase(phase), GetBansForPhase(phase))))
                            .ToArray(),
                    SelectionType = EAutoSelectionType.Randomized,
                    SelectionPhase = phase,
                }.AsErr(Hint<PendingSelection>.HINT),
            _ => new PendingSelection
            {
                Player = LogicalServer.PLAYER_SIDES[0],
                Requirement =
                    selectMethod switch
                    {
                        EPoolSelectMethod.BlindSelect v => new ERequiredSelection.Blind()
                        {
                            SelectionPhase = phase,
                            Count = GetSelectionCountForPhase(phase),
                        },
                        EPoolSelectMethod.DraftSelect v => new ERequiredSelection.Draft()
                        {
                            AllowCopying = v.AllowCopying,
                            BatchSize = v.BatchSize,
                            InitialOffsetSize = v.InitialOffsetSize,
                            SelectionPhase = phase,
                            ThisBatchIndex = 0,
                            TotalCount = GetSelectionCountForPhase(phase),
                        },
                        _ => throw new NotSupportedException(),
                    }
            }.AsOk(Hint<EAcknowledgable.AutoSelected>.HINT),
        };
    }

    private static int[] GenerateRandomSelection(int poolCount, int selectionCount, IEnumerable<int> bans)
    {
        int[] pool = [..Iter.Range(0, poolCount)];
        foreach (int i in bans) pool[i] = -1;
        pool = [..pool.Where(x => x != -1)];
        return new Random().GetItems(pool, selectionCount);
    }
    private int GetSelectionCountForPhase(ESelectionPhase phase) => phase switch
    {
        ESelectionPhase.PassiveBanning => _config.PassiveBanning.Count ?? _config.PassivePool.Passives.Count,
        ESelectionPhase.AbilityBanning => _config.AbilityBanning.Count ?? _config.AbilityPool.Abilities.Count,
        ESelectionPhase.PassivePicking => _config.PassivePicking.Count ?? _config.PassivePool.Passives.Count,
        ESelectionPhase.AbilityPicking => _config.AbilityPicking.Count ?? _config.AbilityPool.Abilities.Count,
        _ => throw new NotSupportedException()
    };

    private int GetPoolCountForPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.PassiveBanning or ESelectionPhase.PassivePicking => _config.PassivePool.Passives.Count,
            ESelectionPhase.AbilityBanning or ESelectionPhase.AbilityPicking => _config.AbilityPool.Abilities.Count,
            _ => throw new NotSupportedException()
        };

    private int[] GetBansForPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.AbilityPicking => _banAnnouncement.RemapAs(x => x.AbilityBans.Map(y => y.Value).Flatten().ToArray()).Or([]),
            ESelectionPhase.PassivePicking => _banAnnouncement.RemapAs(x => x.PassiveBans.Map(y => y.Value).Flatten().ToArray()).Or([]),
            _ => [],
        };
    public IResult<NoVal, Shared.Messages.IServerResponse> ValidateSelection(EMadeSelection selection, EPlayerSide player) => throw new NotImplementedException();
}