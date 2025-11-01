using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public class TraceEntry
    {
        // Adresa instrucțiunii de salt (AdrCrt)
        public ulong Address { get; private set; }

        public ulong TargetAddress { get; private set; }

        // Rezultatul real al saltului (B sau N)
        public BranchOutcome ActualOutcome { get; private set; }

        // Constructor
        public TraceEntry(ulong address, ulong targetAddress, BranchOutcome actualOutcome)
        {
            Address = address;
            TargetAddress = targetAddress;
            ActualOutcome = actualOutcome;
        }
    }
}
