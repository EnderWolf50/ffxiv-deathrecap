using System;
using System.Collections.Generic;

namespace DeathRecap.Events;

public record Death {
    public uint PlayerId { get; internal init; }
    public string PlayerName { get; internal init; } = null!;
    public DateTime TimeOfDeath { get; internal init; }

    public List<CombatEvent> Events { get; internal init; } = null!;

    public string Title {
        get {
            var timeSpan = DateTime.Now.Subtract(TimeOfDeath);

            if (timeSpan <= TimeSpan.FromSeconds(60))
                return Loc.F("{0} seconds ago", timeSpan.Seconds);

            if (timeSpan <= TimeSpan.FromMinutes(60))
                return timeSpan.Minutes > 1 ? Loc.F("{0} minutes ago", timeSpan.Minutes) : Loc.T("about a minute ago");

            return timeSpan.Hours > 1 ? Loc.F("{0} hours ago", timeSpan.Hours) : Loc.T("about an hour ago");
        }
    }
}
