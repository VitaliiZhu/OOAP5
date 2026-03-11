namespace OOAP5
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
            this.btnCreate = new System.Windows.Forms.Button();
            this.cmbRace = new System.Windows.Forms.ComboBox();
            this.cmbWeapon = new System.Windows.Forms.ComboBox();
            this.cmbShield = new System.Windows.Forms.ComboBox();
            this.lstCharacters = new System.Windows.Forms.ListBox();
            this.txtAnalysis = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(13, 102);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(121, 23);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Створити";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // cmbRace
            // 
            this.cmbRace.FormattingEnabled = true;
            this.cmbRace.Location = new System.Drawing.Point(12, 12);
            this.cmbRace.Name = "cmbRace";
            this.cmbRace.Size = new System.Drawing.Size(121, 24);
            this.cmbRace.TabIndex = 1;
            // 
            // cmbWeapon
            // 
            this.cmbWeapon.FormattingEnabled = true;
            this.cmbWeapon.Location = new System.Drawing.Point(12, 42);
            this.cmbWeapon.Name = "cmbWeapon";
            this.cmbWeapon.Size = new System.Drawing.Size(121, 24);
            this.cmbWeapon.TabIndex = 2;
            // 
            // cmbShield
            // 
            this.cmbShield.FormattingEnabled = true;
            this.cmbShield.Location = new System.Drawing.Point(13, 72);
            this.cmbShield.Name = "cmbShield";
            this.cmbShield.Size = new System.Drawing.Size(121, 24);
            this.cmbShield.TabIndex = 3;
            // 
            // lstCharacters
            // 
            this.lstCharacters.FormattingEnabled = true;
            this.lstCharacters.ItemHeight = 16;
            this.lstCharacters.Location = new System.Drawing.Point(140, 12);
            this.lstCharacters.Name = "lstCharacters";
            this.lstCharacters.Size = new System.Drawing.Size(246, 228);
            this.lstCharacters.TabIndex = 4;
            this.lstCharacters.SelectedIndexChanged += new System.EventHandler(this.lstCharacters_SelectedIndexChanged);
            // 
            // txtAnalysis
            // 
            this.txtAnalysis.Location = new System.Drawing.Point(-4, 257);
            this.txtAnalysis.Name = "txtAnalysis";
            this.txtAnalysis.Size = new System.Drawing.Size(390, 96);
            this.txtAnalysis.TabIndex = 5;
            this.txtAnalysis.Text = "";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(391, 365);
            this.Controls.Add(this.txtAnalysis);
            this.Controls.Add(this.lstCharacters);
            this.Controls.Add(this.cmbShield);
            this.Controls.Add(this.cmbWeapon);
            this.Controls.Add(this.cmbRace);
            this.Controls.Add(this.btnCreate);
            this.MinimumSize = new System.Drawing.Size(409, 412);
            this.Name = "Form1";
            this.Text = "Персонажі";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.ComboBox cmbRace;
        private System.Windows.Forms.ComboBox cmbWeapon;
        private System.Windows.Forms.ComboBox cmbShield;
        private System.Windows.Forms.ListBox lstCharacters;
        private System.Windows.Forms.RichTextBox txtAnalysis;
    }
}

