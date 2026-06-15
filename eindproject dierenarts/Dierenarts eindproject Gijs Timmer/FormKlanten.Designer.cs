namespace Dierenarts_eindproject_Gijs_Timmer
{
    partial class FormKlanten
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
            this.txtbx_telefoon = new System.Windows.Forms.TextBox();
            this.txtbx_email = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtbx_stad = new System.Windows.Forms.TextBox();
            this.txtbx_postcode = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtbx_achternaam = new System.Windows.Forms.TextBox();
            this.btn_verwijder = new System.Windows.Forms.Button();
            this.btn_wijzig = new System.Windows.Forms.Button();
            this.btn_toevoeg = new System.Windows.Forms.Button();
            this.txtbx_adres = new System.Windows.Forms.TextBox();
            this.txtbx_voornaam = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lstbx_klanten = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_terug
            // 
            this.btn_terug.Location = new System.Drawing.Point(337, 389);
            this.btn_terug.Name = "btn_terug";
            this.btn_terug.Size = new System.Drawing.Size(90, 37);
            this.btn_terug.TabIndex = 23;
            this.btn_terug.Text = "Terug";
            this.btn_terug.UseVisualStyleBackColor = true;
            this.btn_terug.Click += new System.EventHandler(this.btn_terug_Click);
            // 
            // btn_toonoverzicht
            // 
            this.btn_toonoverzicht.Location = new System.Drawing.Point(102, 390);
            this.btn_toonoverzicht.Name = "btn_toonoverzicht";
            this.btn_toonoverzicht.Size = new System.Drawing.Size(90, 37);
            this.btn_toonoverzicht.TabIndex = 22;
            this.btn_toonoverzicht.Text = "Toon Overzicht";
            this.btn_toonoverzicht.UseVisualStyleBackColor = true;
            this.btn_toonoverzicht.Click += new System.EventHandler(this.btn_toonoverzicht_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtbx_telefoon);
            this.groupBox1.Controls.Add(this.txtbx_email);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtbx_stad);
            this.groupBox1.Controls.Add(this.txtbx_postcode);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtbx_achternaam);
            this.groupBox1.Controls.Add(this.btn_verwijder);
            this.groupBox1.Controls.Add(this.btn_wijzig);
            this.groupBox1.Controls.Add(this.btn_toevoeg);
            this.groupBox1.Controls.Add(this.txtbx_adres);
            this.groupBox1.Controls.Add(this.txtbx_voornaam);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(485, 68);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(219, 316);
            this.groupBox1.TabIndex = 21;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Informatie";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // txtbx_telefoon
            // 
            this.txtbx_telefoon.Location = new System.Drawing.Point(113, 177);
            this.txtbx_telefoon.Name = "txtbx_telefoon";
            this.txtbx_telefoon.Size = new System.Drawing.Size(100, 20);
            this.txtbx_telefoon.TabIndex = 16;
            this.txtbx_telefoon.TextChanged += new System.EventHandler(this.txtbx_telefoon_TextChanged);
            // 
            // txtbx_email
            // 
            this.txtbx_email.Location = new System.Drawing.Point(113, 151);
            this.txtbx_email.Name = "txtbx_email";
            this.txtbx_email.Size = new System.Drawing.Size(100, 20);
            this.txtbx_email.TabIndex = 15;
            this.txtbx_email.TextChanged += new System.EventHandler(this.txtbx_email_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 180);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "Telefoon";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 151);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Email";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // txtbx_stad
            // 
            this.txtbx_stad.Location = new System.Drawing.Point(113, 123);
            this.txtbx_stad.Name = "txtbx_stad";
            this.txtbx_stad.Size = new System.Drawing.Size(100, 20);
            this.txtbx_stad.TabIndex = 12;
            this.txtbx_stad.TextChanged += new System.EventHandler(this.txtbx_stad_TextChanged);
            // 
            // txtbx_postcode
            // 
            this.txtbx_postcode.Location = new System.Drawing.Point(113, 96);
            this.txtbx_postcode.Name = "txtbx_postcode";
            this.txtbx_postcode.Size = new System.Drawing.Size(100, 20);
            this.txtbx_postcode.TabIndex = 11;
            this.txtbx_postcode.TextChanged += new System.EventHandler(this.txtbx_postcode_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(7, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Stad";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 13);
            this.label4.TabIndex = 1;
            this.label4.Text = "Adres";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Postcode";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtbx_achternaam
            // 
            this.txtbx_achternaam.Location = new System.Drawing.Point(113, 44);
            this.txtbx_achternaam.Name = "txtbx_achternaam";
            this.txtbx_achternaam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_achternaam.TabIndex = 5;
            this.txtbx_achternaam.TextChanged += new System.EventHandler(this.txtbx_achternaam_TextChanged);
            // 
            // btn_verwijder
            // 
            this.btn_verwijder.Location = new System.Drawing.Point(10, 279);
            this.btn_verwijder.Name = "btn_verwijder";
            this.btn_verwijder.Size = new System.Drawing.Size(203, 27);
            this.btn_verwijder.TabIndex = 8;
            this.btn_verwijder.Text = "Verwijderen";
            this.btn_verwijder.UseVisualStyleBackColor = true;
            this.btn_verwijder.Click += new System.EventHandler(this.btn_verwijder_Click);
            // 
            // btn_wijzig
            // 
            this.btn_wijzig.Location = new System.Drawing.Point(10, 246);
            this.btn_wijzig.Name = "btn_wijzig";
            this.btn_wijzig.Size = new System.Drawing.Size(203, 27);
            this.btn_wijzig.TabIndex = 7;
            this.btn_wijzig.Text = "Wijzigen";
            this.btn_wijzig.UseVisualStyleBackColor = true;
            this.btn_wijzig.Click += new System.EventHandler(this.btn_wijzig_Click);
            // 
            // btn_toevoeg
            // 
            this.btn_toevoeg.Location = new System.Drawing.Point(10, 213);
            this.btn_toevoeg.Name = "btn_toevoeg";
            this.btn_toevoeg.Size = new System.Drawing.Size(203, 27);
            this.btn_toevoeg.TabIndex = 6;
            this.btn_toevoeg.Text = "Toevoegen";
            this.btn_toevoeg.UseVisualStyleBackColor = true;
            this.btn_toevoeg.Click += new System.EventHandler(this.btn_toevoeg_Click);
            // 
            // txtbx_adres
            // 
            this.txtbx_adres.Location = new System.Drawing.Point(113, 70);
            this.txtbx_adres.Name = "txtbx_adres";
            this.txtbx_adres.Size = new System.Drawing.Size(100, 20);
            this.txtbx_adres.TabIndex = 4;
            this.txtbx_adres.TextChanged += new System.EventHandler(this.txtbx_adres_TextChanged);
            // 
            // txtbx_voornaam
            // 
            this.txtbx_voornaam.Location = new System.Drawing.Point(113, 13);
            this.txtbx_voornaam.Name = "txtbx_voornaam";
            this.txtbx_voornaam.Size = new System.Drawing.Size(100, 20);
            this.txtbx_voornaam.TabIndex = 3;
            this.txtbx_voornaam.TextChanged += new System.EventHandler(this.txtbx_voornaam_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 2;
            this.label5.Text = "Achternaam";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Voornaam";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lstbx_klanten
            // 
            this.lstbx_klanten.FormattingEnabled = true;
            this.lstbx_klanten.Location = new System.Drawing.Point(102, 68);
            this.lstbx_klanten.Name = "lstbx_klanten";
            this.lstbx_klanten.Size = new System.Drawing.Size(325, 316);
            this.lstbx_klanten.TabIndex = 20;
            this.lstbx_klanten.SelectedIndexChanged += new System.EventHandler(this.lstbx_klanten_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(96, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 31);
            this.label1.TabIndex = 19;
            this.label1.Text = "Klanten";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // FormKlanten
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btn_terug);
            this.Controls.Add(this.btn_toonoverzicht);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lstbx_klanten);
            this.Controls.Add(this.label1);
            this.Name = "FormKlanten";
            this.Text = "FormKlanten";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_terug;
        private System.Windows.Forms.Button btn_toonoverzicht;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtbx_telefoon;
        private System.Windows.Forms.TextBox txtbx_email;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtbx_stad;
        private System.Windows.Forms.TextBox txtbx_postcode;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtbx_achternaam;
        private System.Windows.Forms.Button btn_verwijder;
        private System.Windows.Forms.Button btn_wijzig;
        private System.Windows.Forms.Button btn_toevoeg;
        private System.Windows.Forms.TextBox txtbx_adres;
        private System.Windows.Forms.TextBox txtbx_voornaam;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox lstbx_klanten;
        private System.Windows.Forms.Label label1;
    }
}