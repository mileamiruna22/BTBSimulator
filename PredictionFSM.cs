using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public interface IPredictionAutomaton
    {
        // Returneaza predictia (true = Taken, false = Not Taken)
        bool GetPrediction(int currentState);

        // Actualizeaza starea pe baza rezultatului real
        int UpdateState(int currentState, bool actualOutcomeIsTaken);

        // Starea initiala
        int GetInitialState();
    }

    // Implementare pentru 1-bit (ABAB:2)
    // Stare 0 (Predict Not Taken), Stare 1 (Predict Taken)
    public class Automaton1Bit : IPredictionAutomaton
    {
        public bool GetPrediction(int currentState) => currentState == 1;

        public int UpdateState(int currentState, bool actualOutcomeIsTaken)
        {
            // ABAB: Stare(0) + 0 -> A(0); Stare(0) + 1 -> B(1)
            //       Stare(1) + 0 -> A(0); Stare(1) + 1 -> B(1)
            return actualOutcomeIsTaken ? 1 : 0;
        }

        public int GetInitialState() => 0; // Porneste din 'Predict Not Taken'
    }

    // Implementare pentru 2-biti (BCBAADCD)
    // Stare 0 (A), Stare 1 (B), Stare 2 (C), Stare 3 (D)
    public class Automaton2Bit : IPredictionAutomaton
    {
        public bool GetPrediction(int currentState)
        {
            // Predictii: A=0, B=0, C=1, D=1
            return currentState == 2 || currentState == 3;
        }

        public int UpdateState(int currentState, bool actualOutcomeIsTaken)
        {
            int input = actualOutcomeIsTaken ? 1 : 0;

            // Tranzitiile din tabelul BCBAADCD
            switch (currentState)
            {
                case 0: return (input == 0) ? 1 : 2; // A -> 0->B, 1->C
                case 1: return (input == 0) ? 1 : 0; // B -> 0->B, 1->A
                case 2: return (input == 0) ? 0 : 3; // C -> 0->A, 1->D
                case 3: return (input == 0) ? 2 : 3; // D -> 0->C, 1->D
                default: return 0;
            }
        }

        public int GetInitialState() => 0; // Porneste din starea A
    }
}
