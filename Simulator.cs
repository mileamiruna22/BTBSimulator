using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public class Simulator
    {
        private BTB btb;
        private IPredictionAutomaton automaton;
        private SimulationStats stats;

        public SimulationStats Run(
            int btbSize,
            ArchitectureType archType,
            AutomatonType autoType,
            List<TraceEntry> instructions)
        {
            // 1. Initializare
            bool isFullyAssoc = (archType == ArchitectureType.FullyAssociative);
            btb = new BTB(btbSize, isFullyAssoc);
            stats = new SimulationStats();

            if (autoType == AutomatonType.OneBit)
                automaton = new Automaton1Bit();
            else
                automaton = new Automaton2Bit();

            // 2. Procesare instructiuni
            foreach (var instr in instructions)
            {
                ProcessInstruction(instr);
            }

            // 3. Returnare rezultate
            return stats;
        }

        private void ProcessInstruction(TraceEntry instr)
        {
            stats.TotalBranches++;
            btb.IncrementClock();

            int btbIndex = btb.Find(instr.Pc);
            bool isHit = (btbIndex != -1);

            if (isHit)
            {
                stats.BtbHits++;
                BtbEntry entry = btb.GetEntry(btbIndex);

                // 1. Obtinem predictia
                bool predictedOutcome = automaton.GetPrediction(entry.PredictionState);

                // 2. Verificam predictia
                bool isCorrect = (predictedOutcome == instr.ActualOutcomeIsTaken);

                // Verificare suplimentara (caz EX3): daca am prezis Taken,
                // adresa tinta e corecta?
                if (isCorrect && predictedOutcome == true)
                {
                    if (entry.TargetPc != instr.Target)
                    {
                        // Predictie de directie corecta (Taken), dar adresa tinta gresita!
                        isCorrect = false;
                        // Actualizam adresa tinta in BTB
                        entry.TargetPc = instr.Target;
                    }
                }

                if (isCorrect)
                    stats.CorrectPredictions++;
                else
                    stats.IncorrectPredictions++;

                // 3. Actualizam starea automatului
                entry.PredictionState = automaton.UpdateState(
                    entry.PredictionState,
                    instr.ActualOutcomeIsTaken // Rezultatul real
                );
            }
            else // BTB MISS
            {
                stats.BtbMisses++;

                // Predictia implicita la MISS este "Not Taken"
                bool predictedOutcome = false;

                if (predictedOutcome == instr.ActualOutcomeIsTaken)
                    stats.CorrectPredictions++; // Real: Not Taken
                else
                    stats.IncorrectPredictions++; // Real: Taken

                // 4. Adaugam intrarea in BTB (cazul EX1)
                int indexToInsert = btb.GetIndexForNewEntry(instr.Pc);
                BtbEntry newEntry = btb.GetEntry(indexToInsert);

                newEntry.IsValid = true;
                newEntry.BranchPc = instr.Pc;
                newEntry.TargetPc = instr.Target;
                newEntry.LruCounter = btb.GetEntry(indexToInsert).LruCounter; // Pastram LruCounter-ul din BTB (actualizat de Find/Increment)

                // Setam starea initiala si o actualizam imediat
                int initialState = automaton.GetInitialState();
                newEntry.PredictionState = automaton.UpdateState(
                    initialState,
                    instr.ActualOutcomeIsTaken
                );
            }
        }
    }
}
