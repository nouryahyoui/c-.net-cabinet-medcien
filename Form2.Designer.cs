namespace cabinetmedcien
{
    partial class Form2
    {
        
        private System.ComponentModel.IContainer components = null;

        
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.label1 = new System.Windows.Forms.Label();
            this.txt_nom_patient = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txt_prenom_patient = new System.Windows.Forms.TextBox();
            this.txt_TEL_patient = new System.Windows.Forms.TextBox();
            this.txt_adresse_patient = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmb_genre = new System.Windows.Forms.ComboBox();
            this.dtp_naissance = new System.Windows.Forms.DateTimePicker();
            this.btnajouter = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(292, 82);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nom";
            // 
            // txt_nom_patient
            // 
            this.txt_nom_patient.Location = new System.Drawing.Point(404, 76);
            this.txt_nom_patient.Name = "txt_nom_patient";
            this.txt_nom_patient.Size = new System.Drawing.Size(100, 22);
            this.txt_nom_patient.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(292, 137);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 18);
            this.label2.TabIndex = 2;
            this.label2.Text = "Prénom";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(273, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Téléphone";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(273, 260);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 18);
            this.label4.TabIndex = 4;
            this.label4.Text = "Genre";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(273, 310);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(150, 18);
            this.label5.TabIndex = 5;
            this.label5.Text = "Date de Naissance";
            // 
            // txt_prenom_patient
            // 
            this.txt_prenom_patient.Location = new System.Drawing.Point(404, 131);
            this.txt_prenom_patient.Name = "txt_prenom_patient";
            this.txt_prenom_patient.Size = new System.Drawing.Size(100, 22);
            this.txt_prenom_patient.TabIndex = 6;
            this.txt_prenom_patient.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txt_TEL_patient
            // 
            this.txt_TEL_patient.Location = new System.Drawing.Point(404, 191);
            this.txt_TEL_patient.Name = "txt_TEL_patient";
            this.txt_TEL_patient.Size = new System.Drawing.Size(100, 22);
            this.txt_TEL_patient.TabIndex = 7;
            // 
            // txt_adresse_patient
            // 
            this.txt_adresse_patient.Location = new System.Drawing.Point(404, 360);
            this.txt_adresse_patient.Name = "txt_adresse_patient";
            this.txt_adresse_patient.Size = new System.Drawing.Size(100, 22);
            this.txt_adresse_patient.TabIndex = 10;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(273, 360);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 18);
            this.label6.TabIndex = 11;
            this.label6.Text = "Adresse";
            // 
            // cmb_genre
            // 
            this.cmb_genre.FormattingEnabled = true;
            this.cmb_genre.Location = new System.Drawing.Point(404, 252);
            this.cmb_genre.Name = "cmb_genre";
            this.cmb_genre.Size = new System.Drawing.Size(121, 24);
            this.cmb_genre.TabIndex = 12;
            // 
            // dtp_naissance
            // 
            this.dtp_naissance.Location = new System.Drawing.Point(449, 310);
            this.dtp_naissance.Name = "dtp_naissance";
            this.dtp_naissance.Size = new System.Drawing.Size(200, 22);
            this.dtp_naissance.TabIndex = 13;
            // 
            // btnajouter
            // 
            this.btnajouter.Image = ((System.Drawing.Image)(resources.GetObject("btnajouter.Image")));
            this.btnajouter.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.btnajouter.Location = new System.Drawing.Point(627, 170);
            this.btnajouter.Name = "btnajouter";
            this.btnajouter.Size = new System.Drawing.Size(161, 59);
            this.btnajouter.TabIndex = 14;
            this.btnajouter.Text = "ajouter";
            this.btnajouter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnajouter.UseVisualStyleBackColor = true;
            this.btnajouter.Click += new System.EventHandler(this.btnajouter_Click);
            this.btnajouter.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.btnajouter_KeyPress);
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Location = new System.Drawing.Point(2, -3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(202, 331);
            this.panel1.TabIndex = 16;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnajouter);
            this.Controls.Add(this.dtp_naissance);
            this.Controls.Add(this.cmb_genre);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txt_adresse_patient);
            this.Controls.Add(this.txt_TEL_patient);
            this.Controls.Add(this.txt_prenom_patient);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_nom_patient);
            this.Controls.Add(this.label1);
            this.ForeColor = System.Drawing.Color.Purple;
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_nom_patient;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txt_prenom_patient;
        private System.Windows.Forms.TextBox txt_TEL_patient;
        private System.Windows.Forms.TextBox txt_adresse_patient;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmb_genre;
        private System.Windows.Forms.DateTimePicker dtp_naissance;
        private System.Windows.Forms.Button btnajouter;
        private System.Windows.Forms.Panel panel1;
    }
}