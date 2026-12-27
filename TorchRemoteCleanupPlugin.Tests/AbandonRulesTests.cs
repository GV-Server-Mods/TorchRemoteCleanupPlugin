using Xunit;

namespace RemoteAbandon.Tests
{
    /// <summary>Remote abandon touches only what the requesting player owns or built (audit C1).</summary>
    public class AbandonRulesTests
    {
        private const long Me = 101;
        private const long FactionMate = 202;
        private const long Enemy = 303;
        private const long Nobody = 0;

        [Fact]
        public void Player_who_built_nothing_on_the_grid_is_refused()
        {
            Assert.False(AbandonRules.MayAbandon(Me, blocksBuiltBySender: 0));
            Assert.False(AbandonRules.MayAbandon(Nobody, blocksBuiltBySender: 5));
            Assert.True(AbandonRules.MayAbandon(Me, blocksBuiltBySender: 1));
        }

        [Fact]
        public void Only_my_own_terminal_blocks_lose_their_owner()
        {
            Assert.True(AbandonRules.ResetsOwnership(ownerId: Me, senderId: Me));
            Assert.False(AbandonRules.ResetsOwnership(ownerId: FactionMate, senderId: Me));
            Assert.False(AbandonRules.ResetsOwnership(ownerId: Enemy, senderId: Me));
            Assert.False(AbandonRules.ResetsOwnership(ownerId: Nobody, senderId: Me));
        }

        [Fact]
        public void Captured_ship_keeps_its_captors_power_on()
        {
            // I built the reactor, the enemy hacked it: it is theirs now.
            Assert.False(AbandonRules.Depowers(ownerId: Enemy, builtBy: Me, senderId: Me));
        }

        [Fact]
        public void My_power_blocks_and_unowned_ones_I_built_switch_off()
        {
            Assert.True(AbandonRules.Depowers(ownerId: Me, builtBy: FactionMate, senderId: Me));
            Assert.True(AbandonRules.Depowers(ownerId: Nobody, builtBy: Me, senderId: Me));
            Assert.False(AbandonRules.Depowers(ownerId: Nobody, builtBy: FactionMate, senderId: Me));
            Assert.False(AbandonRules.Depowers(ownerId: FactionMate, builtBy: FactionMate, senderId: Me));
        }

        [Fact]
        public void Claim_beacons_of_others_survive_when_preserved()
        {
            Assert.False(AbandonRules.DestroysBeacon(ownerId: Enemy, builtBy: Me, senderId: Me, preserveOthers: true));
            Assert.True(AbandonRules.DestroysBeacon(ownerId: Enemy, builtBy: Me, senderId: Me, preserveOthers: false));
            Assert.True(AbandonRules.DestroysBeacon(ownerId: Me, builtBy: FactionMate, senderId: Me, preserveOthers: true));
            Assert.True(AbandonRules.DestroysBeacon(ownerId: Nobody, builtBy: Me, senderId: Me, preserveOthers: true));
            Assert.False(AbandonRules.DestroysBeacon(ownerId: Nobody, builtBy: FactionMate, senderId: Me, preserveOthers: true));
        }
    }
}
