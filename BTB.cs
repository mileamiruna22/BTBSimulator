using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public class BTB
    {
        private BtbEntry[] table;
        private int size;
        private bool isFullyAssociative;
        private ulong lruClock;

        public BTB(int size, bool isFullyAssociative)
        {
            this.size = size;
            this.isFullyAssociative = isFullyAssociative;
            this.lruClock = 0;

            // Initializare tabela
            table = new BtbEntry[size];
            for (int i = 0; i < size; i++)
            {
                table[i] = new BtbEntry();
            }
        }

        public void IncrementClock()
        {
            lruClock++;
        }

        // Cauta o intrare si returneaza indexul. Returneaza -1 daca e MISS.
        public int Find(uint pc)
        {
            if (isFullyAssociative)
            {
                for (int i = 0; i < size; i++)
                {
                    if (table[i].IsValid && table[i].BranchPc == pc)
                    {
                        table[i].LruCounter = lruClock; // Update LRU la HIT
                        return i;
                    }
                }
                return -1; // MISS
            }
            else // Direct Mapat
            {
                int index = (int)(pc % size);
                if (table[index].IsValid && table[index].BranchPc == pc)
                {
                    table[index].LruCounter = lruClock; // Update LRU (desi nu e strict necesar pt direct-mapped)
                    return index; // HIT (Tag match)
                }
                return -1; // MISS (Tag mismatch sau intrare invalida)
            }
        }

        // Gaseste un index pentru a insera o intrare noua
        public int GetIndexForNewEntry(uint pc)
        {
            if (isFullyAssociative)
            {
                // Cauta un slot liber
                for (int i = 0; i < size; i++)
                    if (!table[i].IsValid) return i;

                // Nu sunt sloturi libere, gaseste victima LRU
                ulong minLru = ulong.MaxValue;
                int victimIndex = 0;
                for (int i = 0; i < size; i++)
                {
                    if (table[i].LruCounter < minLru)
                    {
                        minLru = table[i].LruCounter;
                        victimIndex = i;
                    }
                }
                return victimIndex;
            }
            else // Direct Mapat
            {
                return (int)(pc % size); // Indexul e fix
            }
        }

        // Returneaza intrarea de la un index
        public BtbEntry GetEntry(int index)
        {
            return table[index];
        }
    }
}
