namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData.PreLobby;
using Shared.MessageData;
using Shared.GameConfig;

internal class PregameSelectionRunner
{
    public IOption<KeyValuePair<EPlayerSide, ERequiredSelection>> PendingSelection { get; private set; }
    public IReadOnlyList<KeyValuePair<EPlayerSide, ITiple<ERequiredSelection, EMadeSelection>>> MadeSelections => _madeSelections;

    private readonly List<KeyValuePair<EPlayerSide, ITiple<ERequiredSelection, EMadeSelection>>> _madeSelections;
    private readonly WaniaConfig _config;

    public PregameSelectionRunner(WaniaConfig config)
    {
        _config = config;
        _madeSelections = new();
        PendingSelection = new None<KeyValuePair<EPlayerSide, ERequiredSelection>>();
    }

    public abstract record EPostAction
    {
        public sealed record AnnounceBans : EPostAction
        {
            public required KeyValuePair<EPlayerSide, int[]>[] AbilityBans { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] PassiveBans { get; init; }
        }

        public sealed record AnnounceDraftBatch : EPostAction
        {
            public required EMadeSelection.Draft Selection { get; init; }
        }

        public sealed record AnnouncePicks : EPostAction
        {
            public required KeyValuePair<EPlayerSide, int[]>[] AbilityPicks { get; init; }
            public required KeyValuePair<EPlayerSide, int[]>[] PassivePicks { get; init; }
        }

        public sealed record Finished : EPostAction;

        public sealed record RequireNextSelection : EPostAction
        {
            public required ERequiredSelection RequiredSelection { get; init; }
        }
    }

    public EPostAction[] DoSelection(EMadeSelection selection, EPlayerSide player) => throw new NotImplementedException();
    public IResult<NoVal, Shared.Messages.IServerResponse> ValidateSelection(EMadeSelection selection, EPlayerSide player) => throw new NotImplementedException();
}