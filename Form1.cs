using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BTBSimulator
{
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
            // 1. Populam ComboBox-ul pentru Arhitectura
            cmbArchitectureType.Items.Clear();
            cmbArchitectureType.Items.Add("Direct Mapat");
            cmbArchitectureType.Items.Add("Complet Asociativ");
            cmbArchitectureType.SelectedIndex = 0; // Default: Direct Mapat

            // 2. Populam ComboBox-ul pentru Automat (NOU)
            // Asigura-te ca acest control exista in Designer cu numele 'cmbAutomatonType'
            cmbAutomationType.Items.Clear();
            cmbAutomationType.Items.Add("1-bit (ABAB:2)");
            cmbAutomationType.Items.Add("2-bit (BCBAADCD)");
            cmbAutomationType.SelectedIndex = 0; // Default: 1-bit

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
                // 1. Colectare setari din UI

                // Dimensiunea ramane hard-codata (sau poti adauga un NumericUpDown daca vrei sa revii la el)
                int btbSize = 512;

                // --- MODIFICARE: Citim Automat-ul din ComboBox ---
                AutomatonType autoType;

                // Verificam ce a selectat utilizatorul (cautam textul "1-bit")
                if (cmbAutomationType.SelectedItem.ToString().Contains("1-bit"))
                {
                    autoType = AutomatonType.OneBit;
                }
                else
                {
                    autoType = AutomatonType.TwoBit;
                }
                // --------------------------------------------------

                // Citim Arhitectura din ComboBox
                ArchitectureType archType = (cmbArchitectureType.SelectedItem.ToString() == "Complet Asociativ")
                    ? ArchitectureType.FullyAssociative
                    : ArchitectureType.DirectMapped;

                // 2. Creare si rulare simulator
                Simulator simulator = new Simulator();
                SimulationStats results = simulator.Run(btbSize, archType, autoType, this.loadedTrace);

                // 3. Afisare rezultate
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