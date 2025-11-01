using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public static class TraceParser
    {
        public static List<TraceEntry> ParseFile(string filePath)
        {
            var entries = new List<TraceEntry>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("Fișierul trace nu a fost găsit!", filePath);
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 3)
                {
                    continue;
                }

                try
                {
                    char branchTypeChar = parts[0][0];
                    BranchOutcome outcome;

                    if (branchTypeChar == 'B')
                    {
                        outcome = BranchOutcome.Taken;
                    }
                    else if (branchTypeChar == 'N')
                    {
                        outcome = BranchOutcome.NotTaken;
                    }
                    else
                    {
                        continue;
                    }

                    ulong address = ulong.Parse(parts[1], NumberStyles.HexNumber);

                    ulong targetAddress = ulong.Parse(parts[2], NumberStyles.HexNumber);

                    entries.Add(new TraceEntry(address, targetAddress, outcome));
                }
                catch (System.Exception ex)
                {
                    throw new FormatException($"Eroare la parsarea liniei: '{line}'. Detalii: {ex.Message}");
                }
            }

            return entries;
        }
    }
}
