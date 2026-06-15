namespace Dierenarts_eindproject_Gijs_Timmer
{
    partial class formMedicatie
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
            this.btn_terug = new System.Windows.Forms.Button();
            this.btn_toonoverzicht = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_verwijder = new System.Windows.Forms.Button();
            this.btn_wijzig = new System.Windows.Forms.Button();
            this.btn_toevoeg = new System.Windows.Forms.Button();
            this.txtbx_prijs = new System.Windows.Forms.TextBox();
            this.txtbx_beschrijving = new System.Windows.Forms.TextBox();
            this.txtbx_naam = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_zoeken = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtbx_zoeken = new System.Windows.Forms.TextBox();
            this.lstbx_medicatie = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_terug
            // 
            this.btn_terug.Location = new System.Drawing.Point(323, 389);
            this.btn_terug.Name = "btn_terug";
            this.btn_terug.Size = new System.Drawing.Size(104, 36);
            this.btn_terug.TabIndex = 15;
            this.btn_terug.Text = "Terug";
            this.btn_terug.UseVisualStyleBackColor = true;
            this.btn_terug.Click += new System.EventHandler(this.btn_terug_Click);
            // 
            // btn_toonoverzicht
            // 
            this.btn_toonoverzicht.Location = new System.Drawing.Point(102, 389);
            this.btn_toonoverzicht.Name = "btn_toonoverzicht";
            this.btn_toonoverzicht.Size = new System.Drawing.Size(104, 36);
            this.btn_toonoverzicht.TabIndex = 14;
            this.btn_toonoverzicht.Text = "Toon Overzicht";
            this.btn_toonoverzicht.UseVisualStyleBackColor = true;
            this.btn_toonoverzicht.Click += new System.EventHandler(this.btn_toonoverzicht_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_verwijder);
            this.groupBox1.Controls.Add(this.btn_wijzig);
            this.groupBox1.Controls.Add(this.btn_toevoeg);
            this.groupBox1.Controls.Add(this.txtbx_prijs);
            this.groupBox1.Controls.Add(this.txtbx_beschrijving);
            this.groupBox1.Controls.Add(this.txtbx_naam);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(485, 118);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(219, 227);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informatie";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // btn_verwijder
            // 
            this.btn_verwijder.Location = new System.Drawing.Point(10, 177);
            this.btn_verwijder.Name = "btn_verwijder";
            this.btn_verwijder.Size = new System.Drawing.Size(203, 27);
            this.btn_verwijder.TabIndex = 8;
            this.btn_verwijder.Text = "Verwijderen";
            this.btn_verwijder.UseVisualStyleBackColor = true;
            this.btn_verwijder.Click += new System.EventHandler(this.btn_verwijder_Click_1);
            // 
            // btn_wijzig
            // 
            this.btn_wijzig.Location = new System.Drawing.Point(10, 144);
            this.btn_wijzig.Name = "btn_wijzig";
            this.btn_wijzig.Size = new System.Drawing.Size(203, 27);
            this.btn_wijzig.TabIndex = 7;
            this.btn_wijzig.Text = "Wijzigen";
            this.btn_wijzig.UseVisualStyleBackColor = true;
            this.btn_wijzig.Click += new System.EventHandler(this.btn_wijzig_Click_1);
            // 
            // btn_toevoeg
            // 
            this.btn_toevoeg.Location = new System.Drawing.Point(10, 111);
            this.btn_toevoeg.Name = "btn_toevoeg";
            this.btn_toevoeg.Size = new System.Drawing.Size(203, 27);
            this.btn_toevoeg.TabIndex = 6;
            this.btn_toevoeg.Text = "Toevoegen";
            this.btn_toevoeg.UseVisualStyleBackColor = true;
            this.btn_toevoeg.Click += new System.EventHandler(this.btn_toevoeg_Click_1);
            // 
            // txtbx_prijs
            // 
            this.txtbx_prijs.Location = new System.Drawing.Point(113, 67);
            this.txtbx_prijs.Name = "txtbx_prijs";
            this.txtbx_prijs.Size = new System.Drawing.Size(100, 20);
            this.txtbx_prijs.TabIndex = 5;
            // 
            // txtbx_beschrijving
            // 
            this.txtbx_beschrijving.Location = new System.Drawing.Point(113, 41);
            this.txtbx_beschrijving.Name = "txtbx_beschrijving";
            this.txtbx_beschrijving.Size = new System.Drawing.Size(100, 20);
            this.txtbx_beschrijving.TabIndex = 4;
            // 
            // txtbx_naam
            // 
            this.txtbx_naam.Location = new System.Drawing.Point(113, 13);
            this.txtbx_naam.Name = "txtbx_naam";
            this.txtbx_naam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_naam.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Prijs";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Beschrijving";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Naam";
            // 
            // btn_zoeken
            // 
            this.btn_zoeken.Location = new System.Drawing.Point(343, 89);
            this.btn_zoeken.Name = "btn_zoeken";
            this.btn_zoeken.Size = new System.Drawing.Size(84, 23);
            this.btn_zoeken.TabIndex = 12;
            this.btn_zoeken.Text = "Zoeken";
            this.btn_zoeken.UseVisualStyleBackColor = true;
            this.btn_zoeken.Click += new System.EventHandler(this.btn_zoeken_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(102, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Naam Medicijn";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtbx_zoeken
            // 
            this.txtbx_zoeken.Location = new System.Drawing.Point(185, 91);
            this.txtbx_zoeken.Name = "txtbx_zoeken";
            this.txtbx_zoeken.Size = new System.Drawing.Size(152, 20);
            this.txtbx_zoeken.TabIndex = 10;
            this.txtbx_zoeken.TextChanged += new System.EventHandler(this.txtbx_zoeken_TextChanged);
            // 
            // lstbx_medicatie
            // 
            this.lstbx_medicatie.FormattingEnabled = true;
            this.lstbx_medicatie.Location = new System.Drawing.Point(102, 118);
            this.lstbx_medicatie.Name = "lstbx_medicatie";
            this.lstbx_medicatie.Size = new System.Drawing.Size(325, 264);
            this.lstbx_medicatie.TabIndex = 9;
            this.lstbx_medicatie.SelectedIndexChanged += new System.EventHandler(this.lstbx_medicatie_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(96, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 31);
            this.label1.TabIndex = 8;
            this.label1.Text = "Medicatie";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // formMedicatie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_terug);
            this.Controls.Add(this.btn_toonoverzicht);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btn_zoeken);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtbx_zoeken);
            this.Controls.Add(this.lstbx_medicatie);
            this.Controls.Add(this.label1);
            this.Name = "formMedicatie";
            this.Text = "formMedicatie";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_terug;
        private System.Windows.Forms.Button btn_toonoverzicht;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_verwijder;
        private System.Windows.Forms.Button btn_wijzig;
        private System.Windows.Forms.Button btn_toevoeg;
        private System.Windows.Forms.TextBox txtbx_prijs;
        private System.Windows.Forms.TextBox txtbx_beschrijving;
        private System.Windows.Forms.TextBox txtbx_naam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_zoeken;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtbx_zoeken;
        private System.Windows.Forms.ListBox lstbx_medicatie;
        private System.Windows.Forms.Label label1;
    }
}