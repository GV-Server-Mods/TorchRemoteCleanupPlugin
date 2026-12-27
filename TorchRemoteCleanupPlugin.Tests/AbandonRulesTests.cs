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
        public void Unknown_sender_is_refused_not_handed_to_vanilla_delete()
        {
            // Keen's delete would remove every block built by identity 0: every derelict this plugin made.
            Assert.Equal(AbandonGate.Refuse, AbandonRules.Gate(pluginOn: true, senderId: Nobody, gridFound: true, blocksBuiltBySender: 0));
            Assert.Equal(AbandonGate.Refuse, AbandonRules.Gate(true, Nobody, true, blocksBuiltBySender: 40));
        }

        [Fact]
        public void Request_is_refused_for_a_missing_grid_or_one_I_built_nothing_on()
        {
            Assert.Equal(AbandonGate.Refuse, AbandonRules.Gate(true, Me, gridFound: false, blocksBuiltBySender: 0));
            Assert.Equal(AbandonGate.Refuse, AbandonRules.Gate(true, Me, gridFound: true, blocksBuiltBySender: 0));
            Assert.Equal(AbandonGate.Abandon, AbandonRules.Gate(true, Me, gridFound: true, blocksBuiltBySender: 3));
        }

        [Fact]
        public void Only_a_switched_off_plugin_runs_vanilla_delete()
        {
            Assert.Equal(AbandonGate.Vanilla, AbandonRules.Gate(pluginOn: false, Me, true, 3));
            Assert.Equal(AbandonGate.Vanilla, AbandonRules.Gate(pluginOn: false, Nobody, false, 0));
        }

        [Fact]
        public void Custom_scrap_owner_is_reached_through_Nobody()
        {
            // The server refuses a direct change from one non-zero owner to another.
            Assert.Equal(new[] { 0L }, AbandonRules.OwnerChangeSteps(0L));
            Assert.Equal(new[] { 0L, 777L }, AbandonRules.OwnerChangeSteps(777L));
        }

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
