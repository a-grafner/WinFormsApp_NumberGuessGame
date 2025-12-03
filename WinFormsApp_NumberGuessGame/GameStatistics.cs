using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGuessingGame
{
    // Tracks statistics across multiple games
    public class GameStatistics
    {
        public int TotalGames { get; private set; } = 0;
        public int TotalAttempts { get; private set; } = 0;

        public void AddGame(int attempts)
        {
            TotalGames++;
            TotalAttempts += attempts;
        }

        public double AverageAttempts
        {
            get
            {
                if (TotalGames > 0)
                {
                    return (double)TotalAttempts / TotalGames;
                }
                else
                {
                    return 0;
                }
            }
        }
    }
}