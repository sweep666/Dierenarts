namespace Dierenarts_eindproject_Gijs_Timmer
{
    partial class FormDieren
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
            this.txtbx_klantid = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtbx_gender = new System.Windows.Forms.TextBox();
            this.txtbx_geboortedatum = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_verwijder = new System.Windows.Forms.Button();
            this.btn_wijzig = new System.Windows.Forms.Button();
            this.btn_toevoeg = new System.Windows.Forms.Button();
            this.txtbx_ras = new System.Windows.Forms.TextBox();
            this.txtbx_soort = new System.Windows.Forms.TextBox();
            this.txtbx_naam = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lstbx_dieren = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_terug
            // 
            this.btn_terug.Location = new System.Drawing.Point(337, 383);
            this.btn_terug.Name = "btn_terug";
            this.btn_terug.Size = new System.Drawing.Size(90, 37);
            this.btn_terug.TabIndex = 23;
            this.btn_terug.Text = "Terug";
            this.btn_terug.UseVisualStyleBackColor = true;
            this.btn_terug.Click += new System.EventHandler(this.btn_terug_Click);
            // 
            // btn_toonoverzicht
            // 
            this.btn_toonoverzicht.Location = new System.Drawing.Point(102, 384);
            this.btn_toonoverzicht.Name = "btn_toonoverzicht";
            this.btn_toonoverzicht.Size = new System.Drawing.Size(90, 37);
            this.btn_toonoverzicht.TabIndex = 22;
            this.btn_toonoverzicht.Text = "Toon Overzicht";
            this.btn_toonoverzicht.UseVisualStyleBackColor = true;
            this.btn_toonoverzicht.Click += new System.EventHandler(this.btn_toonoverzicht_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtbx_klantid);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtbx_gender);
            this.groupBox1.Controls.Add(this.txtbx_geboortedatum);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.btn_verwijder);
            this.groupBox1.Controls.Add(this.btn_wijzig);
            this.groupBox1.Controls.Add(this.btn_toevoeg);
            this.groupBox1.Controls.Add(this.txtbx_ras);
            this.groupBox1.Controls.Add(this.txtbx_soort);
            this.groupBox1.Controls.Add(this.txtbx_naam);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(485, 74);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(219, 291);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informatie";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtbx_klantid
            // 
            this.txtbx_klantid.Location = new System.Drawing.Point(113, 45);
            this.txtbx_klantid.Name = "txtbx_klantid";
            this.txtbx_klantid.Size = new System.Drawing.Size(100, 20);
            this.txtbx_klantid.TabIndex = 14;
            this.txtbx_klantid.TextChanged += new System.EventHandler(this.txtbx_klantid_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "KlantId";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // txtbx_gender
            // 
            this.txtbx_gender.Location = new System.Drawing.Point(113, 153);
            this.txtbx_gender.Name = "txtbx_gender";
            this.txtbx_gender.Size = new System.Drawing.Size(100, 20);
            this.txtbx_gender.TabIndex = 12;
            this.txtbx_gender.TextChanged += new System.EventHandler(this.txtbx_gender_TextChanged);
            // 
            // txtbx_geboortedatum
            // 
            this.txtbx_geboortedatum.Location = new System.Drawing.Point(113, 127);
            this.txtbx_geboortedatum.Name = "txtbx_geboortedatum";
            this.txtbx_geboortedatum.Size = new System.Drawing.Size(100, 20);
            this.txtbx_geboortedatum.TabIndex = 11;
            this.txtbx_geboortedatum.TextChanged += new System.EventHandler(this.txtbx_geboortedatum_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 156);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Gender";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Geboortedatum";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // btn_verwijder
            // 
            this.btn_verwijder.Location = new System.Drawing.Point(10, 258);
            this.btn_verwijder.Name = "btn_verwijder";
            this.btn_verwijder.Size = new System.Drawing.Size(203, 27);
            this.btn_verwijder.TabIndex = 8;
            this.btn_verwijder.Text = "Verwijderen";
            this.btn_verwijder.UseVisualStyleBackColor = true;
            this.btn_verwijder.Click += new System.EventHandler(this.btn_verwijder_Click);
            // 
            // btn_wijzig
            // 
            this.btn_wijzig.Location = new System.Drawing.Point(10, 225);
            this.btn_wijzig.Name = "btn_wijzig";
            this.btn_wijzig.Size = new System.Drawing.Size(203, 27);
            this.btn_wijzig.TabIndex = 7;
            this.btn_wijzig.Text = "Wijzigen";
            this.btn_wijzig.UseVisualStyleBackColor = true;
            this.btn_wijzig.Click += new System.EventHandler(this.btn_wijzig_Click);
            // 
            // btn_toevoeg
            // 
            this.btn_toevoeg.Location = new System.Drawing.Point(10, 192);
            this.btn_toevoeg.Name = "btn_toevoeg";
            this.btn_toevoeg.Size = new System.Drawing.Size(203, 27);
            this.btn_toevoeg.TabIndex = 6;
            this.btn_toevoeg.Text = "Toevoegen";
            this.btn_toevoeg.UseVisualStyleBackColor = true;
            this.btn_toevoeg.Click += new System.EventHandler(this.btn_toevoeg_Click);
            // 
            // txtbx_ras
            // 
            this.txtbx_ras.Location = new System.Drawing.Point(113, 98);
            this.txtbx_ras.Name = "txtbx_ras";
            this.txtbx_ras.Size = new System.Drawing.Size(100, 20);
            this.txtbx_ras.TabIndex = 5;
            this.txtbx_ras.TextChanged += new System.EventHandler(this.txtbx_ras_TextChanged);
            // 
            // txtbx_soort
            // 
            this.txtbx_soort.Location = new System.Drawing.Point(113, 72);
            this.txtbx_soort.Name = "txtbx_soort";
            this.txtbx_soort.Size = new System.Drawing.Size(100, 20);
            this.txtbx_soort.TabIndex = 4;
            this.txtbx_soort.TextChanged += new System.EventHandler(this.txtbx_soort_TextChanged);
            // 
            // txtbx_naam
            // 
            this.txtbx_naam.Location = new System.Drawing.Point(113, 13);
            this.txtbx_naam.Name = "txtbx_naam";
            this.txtbx_naam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_naam.TabIndex = 3;
            this.txtbx_naam.TextChanged += new System.EventHandler(this.txtbx_naam_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 101);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Ras";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 75);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(32, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Soort";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Naam";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lstbx_dieren
            // 
            this.lstbx_dieren.FormattingEnabled = true;
            this.lstbx_dieren.Location = new System.Drawing.Point(102, 74);
            this.lstbx_dieren.Name = "lstbx_dieren";
            this.lstbx_dieren.Size = new System.Drawing.Size(325, 303);
            this.lstbx_dieren.TabIndex = 20;
            this.lstbx_dieren.SelectedIndexChanged += new System.EventHandler(this.lstbx_dieren_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(96, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 31);
            this.label1.TabIndex = 19;
            this.label1.Text = "Dieren";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // FormDieren
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_terug);
            this.Controls.Add(this.btn_toonoverzicht);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstbx_dieren);
            this.Controls.Add(this.label1);
            this.Name = "FormDieren";
            this.Text = "FormDieren";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_terug;
        private System.Windows.Forms.Button btn_toonoverzicht;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtbx_klantid;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtbx_gender;
        private System.Windows.Forms.TextBox txtbx_geboortedatum;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_verwijder;
        private System.Windows.Forms.Button btn_wijzig;
        private System.Windows.Forms.Button btn_toevoeg;
        private System.Windows.Forms.TextBox txtbx_ras;
        private System.Windows.Forms.TextBox txtbx_soort;
        private System.Windows.Forms.TextBox txtbx_naam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lstbx_dieren;
        private System.Windows.Forms.Label label1;
    }
}