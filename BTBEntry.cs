using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public class BtbEntry
    {
        // Adresa instructiunii de branch (PC-ul saltului)
        public uint BranchPc { get; set; }

        // Adresa tinta prezisa (Next PC [prezis])
        public uint TargetPc { get; set; }

        // Starea curenta a automatului de predictie (ex: 0, 1, 2, 3 pentru 2-biti)
        public int PredictionState { get; set; }

        // Pentru asociativitate LRU (Least Recently Used)
        public ulong LruCounter { get; set; }

        // Flag pentru a sti daca intrarea e valida
        public bool IsValid { get; set; }

        public BtbEntry()
        {
            IsValid = false;
            LruCounter = 0;
            PredictionState = 0; // Starea initiala
        }
    }
}
