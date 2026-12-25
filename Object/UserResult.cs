using MySqlConnector;
using spikewall.Response;

namespace spikewall.Object
{
    /// <summary>
    /// Class for miscellaneous stats which aren't returned alongside the PlayerState.
    /// </summary>
    public class UserResult
    {
        /// <summary>The highest Total Score the player has ever achieved.</summary>
        public long? totalSumHightScore { get; set; }
        /// <summary>The highest Timed Mode Total Score the player has ever achieved.</summary>
        public long? quickTotalSumHightScore { get; set; }

        /// <summary>The total number of rings ever accumulated by the player.</summary>
        public long? numTakeAllRings { get; set; }
        /// <summary>The total number of red rings ever accumulated by the player.</summary>
        public long? numTakeAllRedRings { get; set; }

        /// <summary>The total number of Chao Roulette spins the player has ever done.</summary>
        public int? numChaoRoulette { get; set; }
        /// <summary>The total number of Item Roulette spins the player has ever done.</summary>
        public int? numItemRoulette { get; set; }

        /// <summary>The total number of jackpots won on the Item Roulette.</summary>
        public int? numJackPot { get; set; }
        /// <summary>The biggest jackpot the player has received, in rings.</summary>
        public long? numMaximumJackPotRings { get; set; }

        /// <summary>The total number of times the player has given support to other players.</summary>
        public int? numSupport { get; set; }

        public SRStatusCode Populate(MySqlConnection conn, string uid)
        {
            var sql = Db.GetCommand(@"SELECT * FROM `sw_userresults` WHERE id = '{0}';", uid);
            var command = new MySqlCommand(sql, conn);

            var reader = command.ExecuteReader();
            if (!reader.HasRows)
            {
                // Somehow failed to find player, return error code
                return SRStatusCode.MissingPlayer;
            }

            reader.Read();

            this.totalSumHightScore = (long)reader.GetUInt64("high_total_score");
            this.quickTotalSumHightScore = (long)reader.GetUInt64("high_quick_total_score");
            this.numTakeAllRings = (long)reader.GetUInt64("total_rings");
            this.numTakeAllRedRings = (long)reader.GetUInt64("total_red_rings");
            this.numChaoRoulette = (int)reader.GetUInt64("chao_roulette_spin_count");
            this.numItemRoulette = (int)reader.GetUInt64("roulette_spin_count");
            this.numJackPot = (int)reader.GetUInt64("num_jackpots");
            this.numMaximumJackPotRings = (long)reader.GetUInt64("best_jackpot");
            this.numSupport = (int)reader.GetUInt32("support");

            return SRStatusCode.Ok;
        }

        public SRStatusCode Save(MySqlConnection conn, string uid)
        {
            var sql = Db.GetCommand(@"UPDATE `sw_userresults` SET 
                                    high_total_score = '{0}',
                                    high_quick_total_score = '{1}',
                                    total_rings = '{2}',
                                    total_red_rings = '{3}',
                                    chao_roulette_spin_count = '{4}',
                                    roulette_spin_count = '{5}',
                                    num_jackpots = '{6}',
                                    best_jackpot = '{7}',
                                    support = '{8}'
                                    WHERE id = '{9}'", 
                                    this.totalSumHightScore, 
                                    this.quickTotalSumHightScore, 
                                    this.numTakeAllRings, 
                                    this.numTakeAllRedRings,
                                    this.numChaoRoulette,
                                    this.numItemRoulette,
                                    this.numJackPot,
                                    this.numMaximumJackPotRings,
                                    this.numSupport,
                                    uid);

            var command = new MySqlCommand(sql, conn);
            int rowsAffected = command.ExecuteNonQuery();

            if (rowsAffected == 0)
            {
                return SRStatusCode.MissingPlayer;
            }

            return SRStatusCode.Ok;
        }

        //public UserResult()
        //{
        //    totalSumHightScore = 0;
        //    quickTotalSumHightScore = 0;
        //    numTakeAllRings = 0;
        //    numTakeAllRedRings = 0;
        //    numChaoRoulette = 0;
        //    numItemRoulette = 0;
        //    numJackPot = 0;
        //    numMaximumJackPotRings = 0;
        //    numSupport = 0;
        //}
    }
}
