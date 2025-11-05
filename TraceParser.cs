using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTBSimulator
{
    public class TraceParser
    {
        public List<TraceEntry> ParseFile(string filePath)
        {
            var instructions = new List<TraceEntry>();

            // Folosim 'using' pentru a ne asigura ca fisierul e inchis corect
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue; // Ignora liniile goale

                    string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length < 3)
                        continue; // Ignora liniile malformate

                    try
                    {
                        string type = parts[0];
                        // IMPORTANT: Adresele sunt in Hexazecimal!
                        uint pc = Convert.ToUInt32(parts[1], 16);
                        uint target = Convert.ToUInt32(parts[2], 16);

                        instructions.Add(new TraceEntry(type, pc, target));
                    }
                    catch (Exception ex)
                    {
                        // Trateaza eroarea de parsare, poate afiseaza un mesaj
                        Console.WriteLine($"Eroare parsare linie: {line}. Eroare: {ex.Message}");
                    }
                }
            }
            return instructions;
        }
    }
}
