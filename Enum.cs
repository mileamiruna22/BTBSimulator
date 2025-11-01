using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public enum BranchOutcome
    {
        NotTaken = 0,
        Taken = 1
    }
    public enum ArchitectureType
    {
        DirectMapped,
        FullyAssociative
    }
}
