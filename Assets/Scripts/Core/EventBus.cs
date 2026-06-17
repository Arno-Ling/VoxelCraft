using System;
using System.Collections.Generic;

namespace VoxelCraft
{
    public enum GameEvent
    {
        OnInventoryChanged,
        OnHealthChanged,
        OnHungerChanged,
        OnBlockBroken,
        OnBlockPlaced,
        OnItemPickup,
        OnPlayerDeath,
        OnDayStart,
        OnNightStart,
        OnDawn,
        OnDusk,
        OnHourChanged,
        OnSave,
        OnLoad,
        OnHotbarSelectionChanged,
        OnBreakProgress,
        OnCraftingResult
    }

    public static class EventBus
    {
        private static readonly Dictionary<GameEvent, Action> eventTable = new Dictionary<GameEvent, Action>();

        public static void Subscribe(GameEvent evt, Action listener)
        {
            if (!eventTable.ContainsKey(evt))
                eventTable[evt] = null;
            eventTable[evt] += listener;
        }

        public static void Unsubscribe(GameEvent evt, Action listener)
        {
            if (eventTable.ContainsKey(evt))
                eventTable[evt] -= listener;
        }

        public static void Publish(GameEvent evt)
        {
            if (eventTable.ContainsKey(evt))
                eventTable[evt]?.Invoke();
        }
    }
}
