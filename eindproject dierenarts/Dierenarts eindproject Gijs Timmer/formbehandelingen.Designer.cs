namespace Dierenarts_eindproject_Gijs_Timmer
{
    partial class formbehandelingen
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
            this.lstbx_opmerkingen = new System.Windows.Forms.ListBox();
            this.btn_terug = new System.Windows.Forms.Button();
            this.btn_toonoverzicht = new System.Windows.Forms.Button();
            this.lstbx_behandelingen = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstbx_opmerkingen
            // 
            this.lstbx_opmerkingen.FormattingEnabled = true;
            this.lstbx_opmerkingen.Location = new System.Drawing.Point(392, 117);
            this.lstbx_opmerkingen.Name = "lstbx_opmerkingen";
            this.lstbx_opmerkingen.Size = new System.Drawing.Size(226, 199);
            this.lstbx_opmerkingen.TabIndex = 26;
            this.lstbx_opmerkingen.SelectedIndexChanged += new System.EventHandler(this.lstbx_opmerkingen_SelectedIndexChanged);
            // 
            // btn_terug
            // 
            this.btn_terug.Location = new System.Drawing.Point(528, 322);
            this.btn_terug.Name = "btn_terug";
            this.btn_terug.Size = new System.Drawing.Size(90, 37);
            this.btn_terug.TabIndex = 25;
            this.btn_terug.Text = "Terug";
            this.btn_terug.UseVisualStyleBackColor = true;
            this.btn_terug.Click += new System.EventHandler(this.btn_terug_Click);
            // 
            // btn_toonoverzicht
            // 
            this.btn_toonoverzicht.Location = new System.Drawing.Point(137, 322);
            this.btn_toonoverzicht.Name = "btn_toonoverzicht";
            this.btn_toonoverzicht.Size = new System.Drawing.Size(90, 37);
            this.btn_toonoverzicht.TabIndex = 24;
            this.btn_toonoverzicht.Text = "Toon Overzicht";
            this.btn_toonoverzicht.UseVisualStyleBackColor = true;
            this.btn_toonoverzicht.Click += new System.EventHandler(this.btn_toonoverzicht_Click);
            // 
            // lstbx_behandelingen
            // 
            this.lstbx_behandelingen.FormattingEnabled = true;
            this.lstbx_behandelingen.Location = new System.Drawing.Point(137, 117);
            this.lstbx_behandelingen.Name = "lstbx_behandelingen";
            this.lstbx_behandelingen.Size = new System.Drawing.Size(226, 199);
            this.lstbx_behandelingen.TabIndex = 23;
            this.lstbx_behandelingen.SelectedIndexChanged += new System.EventHandler(this.lstbx_behandelingen_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(137, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(207, 31);
            this.label1.TabIndex = 22;
            this.label1.Text = "Behandelingen";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // formbehandelingen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lstbx_opmerkingen);
            this.Controls.Add(this.btn_terug);
            this.Controls.Add(this.btn_toonoverzicht);
            this.Controls.Add(this.lstbx_behandelingen);
            this.Controls.Add(this.label1);
            this.Name = "formbehandelingen";
            this.Text = "formbehandelingen";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstbx_opmerkingen;
        private System.Windows.Forms.Button btn_terug;
        private System.Windows.Forms.Button btn_toonoverzicht;
        private System.Windows.Forms.ListBox lstbx_behandelingen;
        private System.Windows.Forms.Label label1;
    }
}