namespace BTBSimulator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.btnRunSimulation = new System.Windows.Forms.Button();
            this.cmbArchitectureType = new System.Windows.Forms.ComboBox();
            this.lblAccuracy = new System.Windows.Forms.Label();
            this.cmbAutomatonType = new System.Windows.Forms.ComboBox();
            this.lblHitRate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.Location = new System.Drawing.Point(12, 12);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(152, 23);
            this.btnLoadFile.TabIndex = 0;
            this.btnLoadFile.Text = "Load Fisier";
            this.btnLoadFile.UseVisualStyleBackColor = true;
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // btnRunSimulation
            // 
            this.btnRunSimulation.Location = new System.Drawing.Point(12, 415);
            this.btnRunSimulation.Name = "btnRunSimulation";
            this.btnRunSimulation.Size = new System.Drawing.Size(152, 23);
            this.btnRunSimulation.TabIndex = 1;
            this.btnRunSimulation.Text = "Run Simulator";
            this.btnRunSimulation.UseVisualStyleBackColor = true;
            this.btnRunSimulation.Click += new System.EventHandler(this.btnRunSimulation_Click);
            // 
            // cmbArchitectureType
            // 
            this.cmbArchitectureType.FormattingEnabled = true;
            this.cmbArchitectureType.Items.AddRange(new object[] {
            "Direct mapat",
            "Complet asociativa"});
            this.cmbArchitectureType.Location = new System.Drawing.Point(12, 95);
            this.cmbArchitectureType.Name = "cmbArchitectureType";
            this.cmbArchitectureType.Size = new System.Drawing.Size(276, 24);
            this.cmbArchitectureType.TabIndex = 2;
            // 
            // lblAccuracy
            // 
            this.lblAccuracy.AutoSize = true;
            this.lblAccuracy.Location = new System.Drawing.Point(638, 359);
            this.lblAccuracy.Name = "lblAccuracy";
            this.lblAccuracy.Size = new System.Drawing.Size(14, 16);
            this.lblAccuracy.TabIndex = 3;
            this.lblAccuracy.Text = "0";
            // 
            // cmbAutomatonType
            // 
            this.cmbAutomatonType.FormattingEnabled = true;
            this.cmbAutomatonType.Items.AddRange(new object[] {
            "1-bit (ABAB:2)",
            "2-bit (BCBAADCD)"});
            this.cmbAutomatonType.Location = new System.Drawing.Point(12, 148);
            this.cmbAutomatonType.Name = "cmbAutomatonType";
            this.cmbAutomatonType.Size = new System.Drawing.Size(276, 24);
            this.cmbAutomatonType.TabIndex = 4;
            // 
            // lblHitRate
            // 
            this.lblHitRate.AutoSize = true;
            this.lblHitRate.Location = new System.Drawing.Point(638, 406);
            this.lblHitRate.Name = "lblHitRate";
            this.lblHitRate.Size = new System.Drawing.Size(14, 16);
            this.lblHitRate.TabIndex = 5;
            this.lblHitRate.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblHitRate);
            this.Controls.Add(this.cmbAutomatonType);
            this.Controls.Add(this.lblAccuracy);
            this.Controls.Add(this.cmbArchitectureType);
            this.Controls.Add(this.btnRunSimulation);
            this.Controls.Add(this.btnLoadFile);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.Button btnRunSimulation;
        private System.Windows.Forms.ComboBox cmbArchitectureType;
        private System.Windows.Forms.Label lblAccuracy;
        private System.Windows.Forms.ComboBox cmbAutomatonType;
        private System.Windows.Forms.Label lblHitRate;
    }
}

