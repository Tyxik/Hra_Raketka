namespace Hra_Raketka
{
    partial class Form1
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txt_Nadpis = new System.Windows.Forms.Label();
            this.HraciPlocha = new System.Windows.Forms.GroupBox();
            this.txtSkore = new System.Windows.Forms.Label();
            this.txtZivoty = new System.Windows.Forms.Label();
            this.txtPalivo = new System.Windows.Forms.Label();
            this.BoxSkore = new System.Windows.Forms.TextBox();
            this.BoxPalivo = new System.Windows.Forms.TextBox();
            this.BoxRaketa = new System.Windows.Forms.PictureBox();
            this.BoxPrekazka = new System.Windows.Forms.PictureBox();
            this.BoxZivoty1 = new System.Windows.Forms.PictureBox();
            this.BoxZivoty2 = new System.Windows.Forms.PictureBox();
            this.BoxZivoty3 = new System.Windows.Forms.PictureBox();
            this.HraciPlocha.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BoxRaketa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxPrekazka)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxZivoty1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxZivoty2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxZivoty3)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_Nadpis
            // 
            this.txt_Nadpis.AutoSize = true;
            this.txt_Nadpis.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.txt_Nadpis.Location = new System.Drawing.Point(513, 27);
            this.txt_Nadpis.Name = "txt_Nadpis";
            this.txt_Nadpis.Size = new System.Drawing.Size(142, 29);
            this.txt_Nadpis.TabIndex = 0;
            this.txt_Nadpis.Text = "Hra Raketa";
            this.txt_Nadpis.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.txt_Nadpis.Click += new System.EventHandler(this.label1_Click);
            // 
            // HraciPlocha
            // 
            this.HraciPlocha.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.HraciPlocha.Controls.Add(this.BoxPrekazka);
            this.HraciPlocha.Controls.Add(this.BoxRaketa);
            this.HraciPlocha.Location = new System.Drawing.Point(12, 59);
            this.HraciPlocha.Name = "HraciPlocha";
            this.HraciPlocha.Size = new System.Drawing.Size(1219, 492);
            this.HraciPlocha.TabIndex = 1;
            this.HraciPlocha.TabStop = false;
            this.HraciPlocha.Text = "groupBox1";
            // 
            // txtSkore
            // 
            this.txtSkore.AutoSize = true;
            this.txtSkore.Location = new System.Drawing.Point(21, 569);
            this.txtSkore.Name = "txtSkore";
            this.txtSkore.Size = new System.Drawing.Size(61, 20);
            this.txtSkore.TabIndex = 2;
            this.txtSkore.Text = "Skore:";
            // 
            // txtZivoty
            // 
            this.txtZivoty.AutoSize = true;
            this.txtZivoty.Location = new System.Drawing.Point(561, 572);
            this.txtZivoty.Name = "txtZivoty";
            this.txtZivoty.Size = new System.Drawing.Size(61, 20);
            this.txtZivoty.TabIndex = 3;
            this.txtZivoty.Text = "Životy:";
            // 
            // txtPalivo
            // 
            this.txtPalivo.AutoSize = true;
            this.txtPalivo.Location = new System.Drawing.Point(1042, 575);
            this.txtPalivo.Name = "txtPalivo";
            this.txtPalivo.Size = new System.Drawing.Size(61, 20);
            this.txtPalivo.TabIndex = 4;
            this.txtPalivo.Text = "Palivo:";
            // 
            // BoxSkore
            // 
            this.BoxSkore.Location = new System.Drawing.Point(88, 566);
            this.BoxSkore.Name = "BoxSkore";
            this.BoxSkore.Size = new System.Drawing.Size(100, 26);
            this.BoxSkore.TabIndex = 5;
            // 
            // BoxPalivo
            // 
            this.BoxPalivo.Location = new System.Drawing.Point(1104, 572);
            this.BoxPalivo.Name = "BoxPalivo";
            this.BoxPalivo.Size = new System.Drawing.Size(100, 26);
            this.BoxPalivo.TabIndex = 6;
            // 
            // BoxRaketa
            // 
            this.BoxRaketa.Image = ((System.Drawing.Image)(resources.GetObject("BoxRaketa.Image")));
            this.BoxRaketa.Location = new System.Drawing.Point(560, 414);
            this.BoxRaketa.Name = "BoxRaketa";
            this.BoxRaketa.Size = new System.Drawing.Size(50, 72);
            this.BoxRaketa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.BoxRaketa.TabIndex = 0;
            this.BoxRaketa.TabStop = false;
            // 
            // BoxPrekazka
            // 
            this.BoxPrekazka.Cursor = System.Windows.Forms.Cursors.Cross;
            this.BoxPrekazka.Image = ((System.Drawing.Image)(resources.GetObject("BoxPrekazka.Image")));
            this.BoxPrekazka.Location = new System.Drawing.Point(537, 65);
            this.BoxPrekazka.Name = "BoxPrekazka";
            this.BoxPrekazka.Size = new System.Drawing.Size(51, 40);
            this.BoxPrekazka.TabIndex = 1;
            this.BoxPrekazka.TabStop = false;
            // 
            // BoxZivoty1
            // 
            this.BoxZivoty1.Image = ((System.Drawing.Image)(resources.GetObject("BoxZivoty1.Image")));
            this.BoxZivoty1.Location = new System.Drawing.Point(618, 557);
            this.BoxZivoty1.Name = "BoxZivoty1";
            this.BoxZivoty1.Size = new System.Drawing.Size(53, 49);
            this.BoxZivoty1.TabIndex = 7;
            this.BoxZivoty1.TabStop = false;
            // 
            // BoxZivoty2
            // 
            this.BoxZivoty2.Image = ((System.Drawing.Image)(resources.GetObject("BoxZivoty2.Image")));
            this.BoxZivoty2.Location = new System.Drawing.Point(677, 557);
            this.BoxZivoty2.Name = "BoxZivoty2";
            this.BoxZivoty2.Size = new System.Drawing.Size(53, 49);
            this.BoxZivoty2.TabIndex = 8;
            this.BoxZivoty2.TabStop = false;
            // 
            // BoxZivoty3
            // 
            this.BoxZivoty3.Image = ((System.Drawing.Image)(resources.GetObject("BoxZivoty3.Image")));
            this.BoxZivoty3.Location = new System.Drawing.Point(736, 557);
            this.BoxZivoty3.Name = "BoxZivoty3";
            this.BoxZivoty3.Size = new System.Drawing.Size(53, 49);
            this.BoxZivoty3.TabIndex = 9;
            this.BoxZivoty3.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1238, 618);
            this.Controls.Add(this.BoxZivoty3);
            this.Controls.Add(this.BoxZivoty2);
            this.Controls.Add(this.BoxZivoty1);
            this.Controls.Add(this.BoxPalivo);
            this.Controls.Add(this.BoxSkore);
            this.Controls.Add(this.txtPalivo);
            this.Controls.Add(this.txtZivoty);
            this.Controls.Add(this.txtSkore);
            this.Controls.Add(this.HraciPlocha);
            this.Controls.Add(this.txt_Nadpis);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 5, 5, 5);
            this.Name = "Form1";
            this.Text = "Hra Raketa";
            this.HraciPlocha.ResumeLayout(false);
            this.HraciPlocha.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BoxRaketa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxPrekazka)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxZivoty1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxZivoty2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BoxZivoty3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txt_Nadpis;
        private System.Windows.Forms.GroupBox HraciPlocha;
        private System.Windows.Forms.Label txtSkore;
        private System.Windows.Forms.Label txtZivoty;
        private System.Windows.Forms.Label txtPalivo;
        private System.Windows.Forms.TextBox BoxSkore;
        private System.Windows.Forms.PictureBox BoxRaketa;
        private System.Windows.Forms.TextBox BoxPalivo;
        private System.Windows.Forms.PictureBox BoxPrekazka;
        private System.Windows.Forms.PictureBox BoxZivoty1;
        private System.Windows.Forms.PictureBox BoxZivoty2;
        private System.Windows.Forms.PictureBox BoxZivoty3;
    }
}

