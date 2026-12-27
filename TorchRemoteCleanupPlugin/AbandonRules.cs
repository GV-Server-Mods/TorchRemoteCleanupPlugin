namespace RemoteAbandon
{
    /// <summary>
    /// Which blocks a remote abandon may touch: only what the requesting player owns or built.
    /// Free of game types so the tests can run without Torch or the dedicated server.
    /// </summary>
    public static class AbandonRules
    {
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
