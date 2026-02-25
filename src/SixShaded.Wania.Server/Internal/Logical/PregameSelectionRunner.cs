namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData.Pregame;
using Shared.MessageData;
using Shared.GameConfig;

/// <summary>
///     Kinda shitty API design but it's internal whatever. <br></br>
///     And *maybe* this whole thing is also a mess in it's implementation.
/// </summary>
internal class PregameSelectionRunner
{
    public IOption<IResult<PendingSelection, EAcknowledgable>> NextSelection { get; private set; }
    public IReadOnlyList<IResult<ConfirmedSelection, EAcknowledgable>> Progression => _progression;
    private readonly List<IResult<ConfirmedSelection, EAcknowledgable>> _progression;
    private readonly WaniaConfig _config;
    private readonly IOption<EAcknowledgable.AnnounceBans> _banAnnouncement;

    public PregameSelectionRunner(WaniaConfig config)
    {
        _config = config;
        _progression = new();
        NextSelection = new None<IResult<PendingSelection, EAcknowledgable>>();
        _banAnnouncement = new None<EAcknowledgable.AnnounceBans>();
    }

    public abstract record EAcknowledgable
    {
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

        public sealed record AutoSelected : EAcknowledgable
        {
            public EAutoSelectionType SelectionType { get; init; }
            public required ESelectionPhase SelectionPhase { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] Selections { get; init; }
        }
    }

    public enum EAutoSelectionType
    {
        Randomized,
    }

    public record ConfirmedSelection
    {
        public required EMadeSelection Selection { get; init; }
        public required EPlayerSide Player { get; init; }
        public required ERequiredSelection Requirement { get; init; }
    }

    public record PendingSelection
    {
        public required EPlayerSide Player { get; init; }
        public required ERequiredSelection Requirement { get; init; }
    }

    public bool AcknowledgePendingAction()
    {
        if (!(NextSelection.Check(out var v) && v.IsErr())) return false;
        NextSelection = GetNextSelection();
        return false;
    }

    /// <summary>
    ///     Assumes selection was validated via ValidateSelection(). <br></br>
    ///     <i>Will break things/throw ungracefully if an invalid selection is given.</i> <br></br>
    /// </summary>
    /// <param name="selection"></param>
    /// <param name="player"></param>
    /// <returns></returns>
    public bool DoSelection(EMadeSelection selection, EPlayerSide player)
    {
        if (!(NextSelection.Check(out var v) && v.CheckOk(out var pending))) return false;
        var fulfilledReq = pending.Requirement;
        var fulfilledReqPhase = fulfilledReq.SelectionPhase;
        _progression.Add(
        new ConfirmedSelection
        {
            Player = player,
            Requirement = fulfilledReq,
            Selection = selection,
        }.AsOk(Hint<EAcknowledgable>.HINT));
        NextSelection = GetNextSelection();
        return true;
    }

    public IResult<NoVal, Shared.Messages.IServerResponse> ValidateSelection(EMadeSelection selection, EPlayerSide player) => throw new NotImplementedException();

    private IOption<EAcknowledgable> GetAnnouncementAfterPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.AbilityBanning =>
                new EAcknowledgable.AnnounceBans
                {
                    AbilityBans = GetSelectionsForPhaseSoFar(ESelectionPhase.AbilityBanning),
                    PassiveBans = GetSelectionsForPhaseSoFar(ESelectionPhase.PassiveBanning),
                }.AsSome(),
            ESelectionPhase.AbilityPicking =>
                new EAcknowledgable.AnnouncePicks
                {
                    AbilityPicks = GetSelectionsForPhaseSoFar(ESelectionPhase.AbilityPicking),
                    PassivePicks = GetSelectionsForPhaseSoFar(ESelectionPhase.PassivePicking),
                }.AsSome(),
            _ => new None<EAcknowledgable>(),
        };

    private int[] GetBansForPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.AbilityPicking => _banAnnouncement.RemapAs(x => x.AbilityBans.Map(y => y.Value).Flatten().ToArray()).Or([]),
            ESelectionPhase.PassivePicking => _banAnnouncement.RemapAs(x => x.PassiveBans.Map(y => y.Value).Flatten().ToArray()).Or([]),
            _ => [],
        };

    // DEV: this whole thing kinda sucks, written while hungry and medicated.
    private IResult<PendingSelection, EAcknowledgable.AutoSelected> GetFirstPendingSelectionForPhase(ESelectionPhase phase)
    {
        var selectMethod = _config.GetSelectMethodByPhase(phase);
        return selectMethod switch
        {
            EPoolSelectMethod.Randomized =>
                new EAcknowledgable.AutoSelected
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
                        EPoolSelectMethod.BlindSelect v => new ERequiredSelection.Blind
                        {
                            SelectionPhase = phase,
                            Count = GetSelectionCountForPhase(phase),
                        },
                        EPoolSelectMethod.DraftSelect v => new ERequiredSelection.Draft
                        {
                            AllowCopying = v.AllowCopying,
                            BatchSize = v.BatchSize,
                            InitialOffsetSize = v.InitialOffsetSize,
                            SelectionPhase = phase,
                            ThisBatchIndex = 0,
                            TotalCount = GetSelectionCountForPhase(phase),
                        },
                        _ => throw new NotSupportedException(),
                    },
            }.AsOk(Hint<EAcknowledgable.AutoSelected>.HINT),
        };
    }

    // this is something.
    private IOption<IResult<PendingSelection, EAcknowledgable>> GetNextSelection()
    {
        if (NextSelection.CheckNone(out var current)) return NextSelection;
        if (current.Split(out var sel, out var ack))
        {
            var phase = sel.Requirement.SelectionPhase;
            int[] selCountThisPhaseByPlayer = new int[LogicalServer.PLAYER_SIDES.Count];
            foreach (var confirmedSel in _progression.Backwards().FilterMap(x => x.TakeOk()).Until(x => x.Requirement.SelectionPhase != phase)) { selCountThisPhaseByPlayer[(int)confirmedSel.Player] += confirmedSel.Selection.Selections.Length; }

            // check continue current phase:
            if (selCountThisPhaseByPlayer.Any(count => count < GetSelectionCountForPhase(phase)))
            {
                var nextPlayer = LogicalServer.PLAYER_SIDES.Repeated(1).After(x => x == sel.Player).GetAt(1).Expect("selecting player was not part of PLAYER_SIDES?");
                var nextSelection =
                    new PendingSelection
                    {
                        Player = nextPlayer,
                        Requirement =
                            sel.Requirement switch
                            {
                                ERequiredSelection.Blind v => v,
                                ERequiredSelection.Draft v => v with
                                {
                                    ThisBatchIndex = v.ThisBatchIndex + 1,
                                },
                                _ => throw new NotSupportedException(),
                            },
                    };
                return nextSelection.AsOk(Hint<EAcknowledgable>.HINT).AsSome();
            }
            return __NormalNext(phase);
        }
        return ack switch
        {
            EAcknowledgable.AnnounceBans =>
                GetFirstPendingSelectionForPhase(ESelectionPhase.PassivePicking).AsSome(),
            EAcknowledgable.AnnouncePicks =>
                new None<IResult<PendingSelection, EAcknowledgable>>(),
            EAcknowledgable.AutoSelected v => __NormalNext(v.SelectionPhase),
            _ => throw new NotSupportedException(),
        };
        IOption<IResult<PendingSelection, EAcknowledgable>> __NormalNext(ESelectionPhase phase)
        {
            return GetAnnouncementAfterPhase(phase)
                .RemapAs(x => x.AsErr(Hint<PendingSelection>.HINT))
                .OrElseTry(() => GetNextPhase(phase).RemapAs(GetFirstPendingSelectionForPhase));
        }
    }

    private int GetPoolCountForPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.PassiveBanning or ESelectionPhase.PassivePicking => _config.PassivePool.Passives.Count,
            ESelectionPhase.AbilityBanning or ESelectionPhase.AbilityPicking => _config.AbilityPool.Abilities.Count,
            _ => throw new NotSupportedException(),
        };

    private int GetSelectionCountForPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.PassiveBanning => _config.PassiveBanning.Count ?? _config.PassivePool.Passives.Count,
            ESelectionPhase.AbilityBanning => _config.AbilityBanning.Count ?? _config.AbilityPool.Abilities.Count,
            ESelectionPhase.PassivePicking => _config.PassivePicking.Count ?? _config.PassivePool.Passives.Count,
            ESelectionPhase.AbilityPicking => _config.AbilityPicking.Count ?? _config.AbilityPool.Abilities.Count,
            _ => throw new NotSupportedException(),
        };

    private KeyValuePair<EPlayerSide, int[]>[] GetSelectionsForPhaseSoFar(ESelectionPhase phase)
    {
        var dict = new Dictionary<EPlayerSide, List<int>>();
        foreach (var node in _progression)
        {
            if (node.Split(out var sel, out var ack))
            {
                if (sel.Requirement.SelectionPhase != phase) continue;
                if (dict.TryGetValue(sel.Player, out var list))
                    list.AddRange(sel.Selection.Selections);
                else
                    dict.Add(sel.Player, [..sel.Selection.Selections]);
            }
            else
            {
                // assumes that auto selections selects for all players (which they do).
                if (ack is EAcknowledgable.AutoSelected auto && auto.SelectionPhase == phase) return auto.Selections;
            }
        }
        return dict.Map(x => new KeyValuePair<EPlayerSide, int[]>(x.Key, x.Value.ToArray())).ToArray();
    }

    private static int[] GenerateRandomSelection(int poolCount, int selectionCount, IEnumerable<int> bans)
    {
        int[] pool = [..Iter.Range(0, poolCount)];
        foreach (int i in bans) pool[i] = -1;
        pool = [..pool.Where(x => x != -1)];
        return new Random().GetItems(pool, selectionCount);
    }

    private static IOption<ESelectionPhase> GetNextPhase(ESelectionPhase phase) =>
        phase switch
        {
            ESelectionPhase.PassiveBanning => ESelectionPhase.AbilityBanning.AsSome(),
            ESelectionPhase.AbilityBanning => ESelectionPhase.PassivePicking.AsSome(),
            ESelectionPhase.PassivePicking => ESelectionPhase.AbilityPicking.AsSome(),
            ESelectionPhase.AbilityPicking => new None<ESelectionPhase>(),
            _ => throw new NotSupportedException(),
        };
}