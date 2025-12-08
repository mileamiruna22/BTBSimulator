using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public class TraceEntry
    {
        public string Type { get; private set; } // BT, BS, NT, BR, MOV
        public uint Pc { get; private set; }      // AdrCrt
        public uint Target { get; private set; }  // AdrDest

        public TraceEntry(string type, uint pc, uint target)
        {
            Type = type;
            Pc = pc;
            Target = target;
        }

        // Proprietate "calculata" care ne spune rezultatul real al saltului
        // Conform doc: BT, BS, BR, MOV sunt "Taken" (1)
        // NT este "Not Taken" (0)
        public bool ActualOutcomeIsTaken
        {
            get
            {
                return Type == "BT" || Type == "BS" ||
                       Type == "BR" || Type == "MOV";
            }
        }
    }
}
