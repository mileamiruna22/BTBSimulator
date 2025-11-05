using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    // In fisierul SimulationStats.cs
    public class SimulationStats
    {
        public long TotalBranches { get; set; }
        public long CorrectPredictions { get; set; }
        public long IncorrectPredictions { get; set; }
        public long BtbHits { get; set; }
        public long BtbMisses { get; set; }

        // Proprietati calculate
        public double Accuracy
        {
            get
            {
                if (TotalBranches == 0) return 0;
                return (double)CorrectPredictions / TotalBranches * 100.0;
            }
        }

        public double HitRate
        {
            get
            {
                long totalAccesses = BtbHits + BtbMisses;
                if (totalAccesses == 0) return 0;
                return (double)BtbHits / totalAccesses * 100.0;
            }
        }

        public void Reset()
        {
            TotalBranches = 0;
            CorrectPredictions = 0;
            IncorrectPredictions = 0;
            BtbHits = 0;
            BtbMisses = 0;
        }
    }
}
