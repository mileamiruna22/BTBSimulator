using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BTBSimulator
{
    // Asigura-te ca ai 'partial' aici
    public partial class Form1 : Form
    {
        // Variabila care retine instructiunile parsate
        private List<TraceEntry> loadedTrace;

        public Form1()
        {
            InitializeComponent();
            InitializeFormState();
        }

        // Functie pentru a seta starea initiala a UI-ului
        private void InitializeFormState()
        {
            // Populam ComboBox-ul ramas
            cmbArchitectureType.Items.Add("Direct Mapat");
            cmbArchitectureType.Items.Add("Complet Asociativ");
            cmbArchitectureType.SelectedIndex = 0; // Selectam "Direct Mapat" ca default

            // Dezactivam butonul de simulare pana se incarca un fisier
            btnRunSimulation.Enabled = false;
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Trace Files (*.tra)|*.tra|All Files (*.*)|*.*";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openDialog.FileName;

                // Am eliminat linia cu txtFilePath.Text

                try
                {
                    TraceParser parser = new TraceParser();
                    this.loadedTrace = parser.ParseFile(filePath);

                    // Activeaza butonul de simulare
                    btnRunSimulation.Enabled = true;

                    MessageBox.Show($"Fișier încărcat. Au fost parsate {this.loadedTrace.Count} instrucțiuni.", "Succes");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare la parsarea fișierului: {ex.Message}", "Eroare");
                    this.loadedTrace = null;
                    btnRunSimulation.Enabled = false;
                }
            }
        }

        private void btnRunSimulation_Click(object sender, EventArgs e)
        {
            if (this.loadedTrace == null || this.loadedTrace.Count == 0)
            {
                MessageBox.Show("Vă rugăm încărcați mai întâi un fișier .tra.", "Eroare");
                return;
            }

            try
            {
                // 1. Colectare setari

                // --- VALORI HARD-CODATE ---
                int btbSize = 512;
                AutomatonType autoType = AutomatonType.TwoBit;
                // --------------------------

                // Singura setare citita din UI
                ArchitectureType archType = (cmbArchitectureType.SelectedItem.ToString() == "Complet Asociativ")
                    ? ArchitectureType.FullyAssociative
                    : ArchitectureType.DirectMapped;

                // 2. Creare si rulare simulator (La fel ca inainte)
                Simulator simulator = new Simulator();
                SimulationStats results = simulator.Run(btbSize, archType, autoType, this.loadedTrace);

                // 3. Afisare rezultate (Doar cele doua label-uri ramase)
                lblAccuracy.Text = $"{results.Accuracy:F2} %";
                lblHitRate.Text = $"{results.HitRate:F2} %";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"A apărut o eroare în timpul simulării: {ex.Message}", "Eroare Simulare");
            }
        }
    }
}