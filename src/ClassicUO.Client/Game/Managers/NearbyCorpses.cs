#nullable enable

using System.Collections.Generic;
using ClassicUO.Game.GameObjects;

namespace ClassicUO.Game.Managers;

/// <summary>
/// Keeps track of the corpses the player can loot from where they stand, and asks the server for what's inside each one.
/// It needs no option to be on: auto open and its options are separate.
/// </summary>
/// <param name="world">The world the player is in.</param>
internal sealed class NearbyCorpses(World world)
{
    /// <summary>How close the server wants the player to be.</summary>
    private const int REACH = 2;

    private const long CHECK_INTERVAL_MS = 200;

    /// <summary>How long a request may wait behind other actions before it's taken for lost.</summary>
    private const long QUEUE_TIME_MS = 10000;

    private readonly CorpseOpenAttempts _attempts = new();
    private HashSet<uint> _inReach = [];
    private long _nextCheck;
    private long _queuedUntil;
    private bool _stopped;

    /// <summary>The corpses in reach, nearest first.</summary>
    public List<Item> InReach { get; private set; } = [];

    /// <summary>Whether a corpse is in reach.</summary>
    /// <param name="serial">The corpse.</param>
    public bool Contains(uint serial) => _inReach.Contains(serial);

    /// <summary>Looks around again when it's time to, and asks for the nearest corpse that hasn't been opened yet.</summary>
    /// <returns>Whether a corpse came into reach or left it.</returns>
    public bool Update()
    {
        if (Time.Ticks < _nextCheck || world.Player == null)
            return false;

        _nextCheck = Time.Ticks + CHECK_INTERVAL_MS;

        List<Item> corpses = [];
        HashSet<uint> serials = [];

        foreach (Item corpse in world.GetCorpseSnapshot())
        {
            if (corpse.IsDestroyed || !corpse.IsCorpse || corpse.Distance > REACH)
                continue;

            corpses.Add(corpse);
            serials.Add(corpse.Serial);
        }

        corpses.Sort((first, second) => first.Distance.CompareTo(second.Distance));

        bool changed = !serials.SetEquals(_inReach);
        InReach = corpses;
        _inReach = serials;
        _attempts.KeepOnly(serials);
        AskForNext();

        return changed;
    }

    /// <summary>Drops the request that's still waiting, if there is one.</summary>
    public void Stop() => _stopped = true;

    /// <summary>
    /// Queues one corpse at a time, so a pile of them doesn't fill the action queue and the nearest always goes first.
    /// </summary>
    private void AskForNext()
    {
        if (Time.Ticks < _queuedUntil || world.Player.IsDead || world.TargetManager.IsTargeting)
            return;

        foreach (Item corpse in InReach)
        {
            // Whether it was opened, not whether it holds anything: an emptied corpse would be opened again and again, and
            // a human one shows what it wears before it's opened.
            if (corpse.Opened || !_attempts.CanTry(corpse.Serial, Time.Ticks))
                continue;

            _queuedUntil = Time.Ticks + QUEUE_TIME_MS;
            Enqueue(corpse.Serial);

            return;
        }
    }

    // The queue drops actions of the OpenCorpse priority while auto open's options forbid them, so this uses the next one up.
    private void Enqueue(uint serial)
    {
        bool sent = false;

        ObjectActionQueue.Instance.Enqueue(
            new ObjectActionQueueItem(() => sent = TryOpen(serial), _ => _queuedUntil = 0)
            {
                TriggersGlobalCooldown = () => sent
            },
            ActionPriority.LootItem
        );
    }

    private bool TryOpen(uint serial)
    {
        Item? corpse = world.Items.Get(serial);

        if (_stopped || corpse is not { IsDestroyed: false, IsCorpse: true, Opened: false } || corpse.Distance > REACH)
            return false;

        _attempts.Add(serial, Time.Ticks);
        GameActions.DoubleClick(world, serial, true, true);

        return true;
    }
}
