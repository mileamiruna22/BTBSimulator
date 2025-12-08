using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public enum ArchitectureType
    {
        DirectMapped,
        FullyAssociative
    }

    public enum AutomatonType
    {
        OneBit, // 1-bit (ABAB:2)
        TwoBit  // 2-bit (BCBAADCD)
    }
}
