namespace Dierenarts_eindproject_Gijs_Timmer
{
    partial class Dashboard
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
            this.buttonTerug = new System.Windows.Forms.Button();
            this.textBoxKlantCount = new System.Windows.Forms.TextBox();
            this.textBoxDierCount = new System.Windows.Forms.TextBox();
            this.textBoxBehandelCount = new System.Windows.Forms.TextBox();
            this.textBoxDokterCount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lstbx_behandelingen = new System.Windows.Forms.ListBox();
            this.lstbx_herkomst = new System.Windows.Forms.ListBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonTerug
            // 
            this.buttonTerug.Location = new System.Drawing.Point(12, 12);
            this.buttonTerug.Name = "buttonTerug";
            this.buttonTerug.Size = new System.Drawing.Size(75, 23);
            this.buttonTerug.TabIndex = 0;
            this.buttonTerug.Text = "Terug";
            this.buttonTerug.UseVisualStyleBackColor = true;
            this.buttonTerug.Click += new System.EventHandler(this.buttonTerug_Click);
            // 
            // textBoxKlantCount
            // 
            this.textBoxKlantCount.Location = new System.Drawing.Point(329, 125);
            this.textBoxKlantCount.Name = "textBoxKlantCount";
            this.textBoxKlantCount.Size = new System.Drawing.Size(100, 20);
            this.textBoxKlantCount.TabIndex = 3;
            this.textBoxKlantCount.TextChanged += new System.EventHandler(this.textBoxKlantCount_TextChanged);
            // 
            // textBoxDierCount
            // 
            this.textBoxDierCount.Location = new System.Drawing.Point(329, 164);
            this.textBoxDierCount.Name = "textBoxDierCount";
            this.textBoxDierCount.Size = new System.Drawing.Size(100, 20);
            this.textBoxDierCount.TabIndex = 4;
            this.textBoxDierCount.TextChanged += new System.EventHandler(this.textBoxDierCount_TextChanged);
            // 
            // textBoxBehandelCount
            // 
            this.textBoxBehandelCount.Location = new System.Drawing.Point(329, 200);
            this.textBoxBehandelCount.Name = "textBoxBehandelCount";
            this.textBoxBehandelCount.Size = new System.Drawing.Size(100, 20);
            this.textBoxBehandelCount.TabIndex = 5;
            this.textBoxBehandelCount.TextChanged += new System.EventHandler(this.textBoxBehandelCount_TextChanged);
            // 
            // textBoxDokterCount
            // 
            this.textBoxDokterCount.Location = new System.Drawing.Point(329, 248);
            this.textBoxDokterCount.Name = "textBoxDokterCount";
            this.textBoxDokterCount.Size = new System.Drawing.Size(100, 20);
            this.textBoxDokterCount.TabIndex = 6;
            this.textBoxDokterCount.TextChanged += new System.EventHandler(this.textBoxDokterCount_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(173, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Aantal klanten";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(173, 171);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Áantal dieren";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(173, 207);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 13);
            this.label3.TabIndex = 9;
            this.label3.Text = "Aantal behandelingen";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(173, 251);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 13);
            this.label4.TabIndex = 10;
            this.label4.Text = "Aantal dokters";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lstbx_behandelingen);
            this.groupBox2.Controls.Add(this.lstbx_herkomst);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(176, 289);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(541, 149);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Details";
            // 
            // lstbx_behandelingen
            // 
            this.lstbx_behandelingen.FormattingEnabled = true;
            this.lstbx_behandelingen.Location = new System.Drawing.Point(289, 41);
            this.lstbx_behandelingen.Name = "lstbx_behandelingen";
            this.lstbx_behandelingen.Size = new System.Drawing.Size(200, 82);
            this.lstbx_behandelingen.TabIndex = 11;
            // 
            // lstbx_herkomst
            // 
            this.lstbx_herkomst.FormattingEnabled = true;
            this.lstbx_herkomst.Location = new System.Drawing.Point(22, 42);
            this.lstbx_herkomst.Name = "lstbx_herkomst";
            this.lstbx_herkomst.Size = new System.Drawing.Size(170, 82);
            this.lstbx_herkomst.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(111, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Herkomst van klanten";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(286, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(190, 13);
            this.label6.TabIndex = 9;
            this.label6.Text = "Aantal behandelingen per behandelaar";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBoxDokterCount);
            this.Controls.Add(this.textBoxBehandelCount);
            this.Controls.Add(this.textBoxDierCount);
            this.Controls.Add(this.textBoxKlantCount);
            this.Controls.Add(this.buttonTerug);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonTerug;
        private System.Windows.Forms.TextBox textBoxKlantCount;
        private System.Windows.Forms.TextBox textBoxDierCount;
        private System.Windows.Forms.TextBox textBoxBehandelCount;
        private System.Windows.Forms.TextBox textBoxDokterCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListBox lstbx_behandelingen;
        private System.Windows.Forms.ListBox lstbx_herkomst;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
    }
}