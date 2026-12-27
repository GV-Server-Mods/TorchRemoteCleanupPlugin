namespace RemoteAbandon
{
    /// <summary>
    /// Which blocks a remote abandon may touch: only what the requesting player owns or built.
    /// Free of game types so the tests can run without Torch or the dedicated server.
    /// </summary>
    public enum AbandonGate
    {
        /// <summary>Let Keen's delete run (plugin off).</summary>
        Vanilla,

        /// <summary>Do nothing: unknown sender, missing grid, or a grid the sender built nothing on.</summary>
        Refuse,

        /// <summary>Run the abandon.</summary>
        Abandon
    }

    public static class AbandonRules
    {
        /// <summary>
        /// What an Info tab remove request does. Only a switched-off plugin hands it to Keen: Keen's delete
        /// removes every block built by the sender's identity, and an unknown sender resolves to 0, which matches
        /// every derelict this plugin made.
        /// </summary>
        public static AbandonGate Gate(bool pluginOn, long senderId, bool gridFound, int blocksBuiltBySender)
        {
            if (!pluginOn)
                return AbandonGate.Vanilla;
            if (!gridFound || !MayAbandon(senderId, blocksBuiltBySender))
                return AbandonGate.Refuse;
            return AbandonGate.Abandon;
        }

        /// <summary>
        /// Owner changes to send, in order. The server only moves a block from one non-zero owner to another
        /// through Nobody (MyCubeGrid.OnChangeOwnerRequest), so a custom owner goes via 0.
        /// </summary>
        public static long[] OwnerChangeSteps(long targetOwnerId)
        {
            return targetOwnerId == 0L ? new[] { 0L } : new[] { 0L, targetOwnerId };
        }

        /// <summary>The Info tab only lists grids the player built on; refuse any other grid ID a client sends.</summary>
        public static bool MayAbandon(long senderId, int blocksBuiltBySender)
        {
            return senderId != 0L && blocksBuiltBySender > 0;
        }

        /// <summary>Beacons the player owns or built; with <paramref name="preserveOthers"/>, never one another identity owns.</summary>
        public static bool DestroysBeacon(long ownerId, long builtBy, long senderId, bool preserveOthers)
        {
            if (preserveOthers && ownerId != 0L && ownerId != senderId)
                return false;
            return ownerId == senderId || builtBy == senderId;
        }

        /// <summary>Power blocks the player owns, or unowned ones the player built.</summary>
        public static bool Depowers(long ownerId, long builtBy, long senderId)
        {
            return ownerId == senderId || (ownerId == 0L && builtBy == senderId);
        }

        /// <summary>Only the player's own terminal blocks; faction members' and captors' blocks keep their owner.</summary>
        public static bool ResetsOwnership(long ownerId, long senderId)
        {
            return senderId != 0L && ownerId == senderId;
        }
    }
}
