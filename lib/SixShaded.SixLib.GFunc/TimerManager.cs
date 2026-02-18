namespace SixShaded.SixLib.GFunc;

using System.Collections.Concurrent;
using NotRust;
using System.Diagnostics;
public class TimerManager : IDisposable, IAsyncDisposable
{
    public record TimerInfo
    {
        public required TimeSpan Duration { get; init; }
        public required DateTime StartTime { get; init; }
        public required Func<object?, Task> EndAction { get; init; }
        public required object? Data { get; init; }
        public DateTime EndTime => StartTime + Duration;
        public required Task AwaitableTask { get; init; }
    }

    public record TimerArgs
    {
        public required TimeSpan Duration { get; init; }
        public required object? Data { get; init; }
        public required Func<object?, Task> Action { get; init; }
    }

    private class Timer
    {
        private readonly CancellationTokenSource _cancelSource;
        private readonly TimerManager _manager;
        private readonly Guid _timerId;

        public Timer(TimerManager manager, Guid timerId, TimerArgs args)
        {
            _manager = manager;
            _timerId = timerId;
            IsWaiting = true;
            Duration = args.Duration;
            Action = args.Action;
            StartTime = DateTime.Now;
            _cancelSource = new();
            Data = args.Data;
            RunningTask = Task.Run(Run);
        }

        public DateTime StartTime { get; }
        public TimeSpan Duration { get; }
        public Func<object?, Task> Action { get; }
        public object? Data { get; }
        public bool IsWaiting { get; private set; }
        public Task RunningTask { get; }

        public bool Cancel()
        {
            if (!IsWaiting) return false;
            _cancelSource.Cancel();
            IsWaiting = false;
            _cancelSource.Dispose();
            _ = _manager._activeTimers.TryRemove(_timerId, out _);
            return true;
        }

        public TimerInfo GetInfo() =>
            new()
            {
                Data = Data,
                AwaitableTask = RunningTask,
                Duration = Duration,
                EndAction = Action,
                StartTime = StartTime,
            };

        private async Task Run()
        {
            await Task.Delay(Duration, _cancelSource.Token);
            IsWaiting = false;
            _ = _manager._activeTimers.TryRemove(_timerId, out _);
            if (!_cancelSource.IsCancellationRequested) await Action(Data);
            _cancelSource.Dispose();
        }
    }

    private readonly DisposeScopeSource _disposeScope;
    private readonly ConcurrentDictionary<Guid, Timer> _activeTimers;

    public TimerManager()
    {
        _disposeScope = new(this);
        _activeTimers = new();
    }

    public IOption<TimerInfo> GetTimer(Guid timerId)
    {
        using (_disposeScope.Scope)
        {
            return _activeTimers.At(timerId).RemapAs(x => x.GetInfo());
        }
    }

    public KeyValuePair<Guid, TimerInfo>[] GetTimers()
    {
        using (_disposeScope.Scope)
        {
            return _activeTimers.Map(x => new KeyValuePair<Guid, TimerInfo>(x.Key, x.Value.GetInfo())).ToArray();
        }
    }

    public IResult<TimerInfo, TimerInfo> AddTimer(Guid timerId, TimerArgs timerArgs)
    {
        using (_disposeScope.Scope)
        {
            if (_activeTimers.TryGetValue(timerId, out var activeTimer))
                return new Err<TimerInfo, TimerInfo>(activeTimer.GetInfo());
            var timer = new Timer(this, timerId, timerArgs);
            _ = _activeTimers.TryAdd(timerId, timer);
            return new Ok<TimerInfo, TimerInfo>(timer.GetInfo());
        }
    }

    public IOption<TimerInfo> CancelTimer(Guid timerId)
    {
        if (!_activeTimers.TryGetValue(timerId, out var activeTimer)) return new None<TimerInfo>();
        _ = activeTimer.Cancel();
        return activeTimer.GetInfo().AsSome();
    }

    public TimerInfo[] CancelAllTimers()
    {
        var timers = _activeTimers.Values;
        foreach (var timer in timers) _ = timer.Cancel();
        return timers.Map(x => x.GetInfo()).ToArray();
    }

    /// <summary>
    /// Sets disposed and immediately cancels all timers.
    /// </summary>
    public void Dispose()
    {
        if (!_disposeScope.SetDisposed()) return;
        _ = CancelAllTimers();
    }

    /// <summary>
    /// Sets disposed and waits for all active timers to finish.
    /// </summary>
    /// <returns></returns>
    public async ValueTask DisposeAsync()
    {
        if (!_disposeScope.SetDisposed()) return;
        if (_activeTimers.Count > 0)
        {
            await Task.WhenAll(_activeTimers.Values.Map(x => x.RunningTask));
        }
        Debug.Assert(_activeTimers.Count == 0);
    }
}