namespace cabinetmedcien
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prénom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TEL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Genre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateNaissance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Adresse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnmodifier = new System.Windows.Forms.Button();
            this.btnsuprimmer = new System.Windows.Forms.Button();
            this.Exporterlaliste = new System.Windows.Forms.Button();
            this.lbl_heure = new System.Windows.Forms.Label();
            this.timer5 = new System.Windows.Forms.Timer(this.components);
            this.btnQuitter = new System.Windows.Forms.Button();
            this.btnhistory = new System.Windows.Forms.Button();
            this.btnajouter = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Nom,
            this.Prénom,
            this.TEL,
            this.Genre,
            this.DateNaissance,
            this.Adresse});
            this.dataGridView1.GridColor = System.Drawing.Color.Purple;
            this.dataGridView1.Location = new System.Drawing.Point(-8, 100);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1006, 118);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.Width = 125;
            // 
            // Nom
            // 
            this.Nom.HeaderText = "Nom";
            this.Nom.MinimumWidth = 6;
            this.Nom.Name = "Nom";
            this.Nom.Width = 125;
            // 
            // Prénom
            // 
            this.Prénom.HeaderText = "Prénom";
            this.Prénom.MinimumWidth = 6;
            this.Prénom.Name = "Prénom";
            this.Prénom.Width = 125;
            // 
            // TEL
            // 
            this.TEL.HeaderText = "TEL";
            this.TEL.MinimumWidth = 6;
            this.TEL.Name = "TEL";
            this.TEL.Width = 125;
            // 
            // Genre
            // 
            this.Genre.HeaderText = "Genre";
            this.Genre.MinimumWidth = 6;
            this.Genre.Name = "Genre";
            this.Genre.Width = 125;
            // 
            // DateNaissance
            // 
            this.DateNaissance.HeaderText = "DateNaissance";
            this.DateNaissance.MinimumWidth = 6;
            this.DateNaissance.Name = "DateNaissance";
            this.DateNaissance.Width = 125;
            // 
            // Adresse
            // 
            this.Adresse.HeaderText = "Adresse";
            this.Adresse.MinimumWidth = 6;
            this.Adresse.Name = "Adresse";
            this.Adresse.Width = 125;
            // 
            // btnmodifier
            // 
            this.btnmodifier.BackColor = System.Drawing.Color.White;
            this.btnmodifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmodifier.ForeColor = System.Drawing.Color.Purple;
            this.btnmodifier.Image = ((System.Drawing.Image)(resources.GetObject("btnmodifier.Image")));
            this.btnmodifier.ImageAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnmodifier.Location = new System.Drawing.Point(20, 102);
            this.btnmodifier.Name = "btnmodifier";
            this.btnmodifier.Size = new System.Drawing.Size(226, 85);
            this.btnmodifier.TabIndex = 2;
            this.btnmodifier.Text = "modifier";
            this.btnmodifier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnmodifier.UseVisualStyleBackColor = false;
            this.btnmodifier.Click += new System.EventHandler(this.btnmodifier_Click);
            // 
            // btnsuprimmer
            // 
            this.btnsuprimmer.BackColor = System.Drawing.Color.White;
            this.btnsuprimmer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsuprimmer.ForeColor = System.Drawing.Color.Purple;
            this.btnsuprimmer.Image = ((System.Drawing.Image)(resources.GetObject("btnsuprimmer.Image")));
            this.btnsuprimmer.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnsuprimmer.Location = new System.Drawing.Point(20, 213);
            this.btnsuprimmer.Name = "btnsuprimmer";
            this.btnsuprimmer.Size = new System.Drawing.Size(226, 79);
            this.btnsuprimmer.TabIndex = 3;
            this.btnsuprimmer.Text = "supprimer";
            this.btnsuprimmer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsuprimmer.UseVisualStyleBackColor = false;
            this.btnsuprimmer.Click += new System.EventHandler(this.btnsuprimmer_Click);
            // 
            // Exporterlaliste
            // 
            this.Exporterlaliste.BackColor = System.Drawing.Color.White;
            this.Exporterlaliste.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Exporterlaliste.ForeColor = System.Drawing.Color.Purple;
            this.Exporterlaliste.Image = ((System.Drawing.Image)(resources.GetObject("Exporterlaliste.Image")));
            this.Exporterlaliste.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.Exporterlaliste.Location = new System.Drawing.Point(8, 8);
            this.Exporterlaliste.Name = "Exporterlaliste";
            this.Exporterlaliste.Size = new System.Drawing.Size(256, 88);
            this.Exporterlaliste.TabIndex = 4;
            this.Exporterlaliste.Text = "Exporter la liste";
            this.Exporterlaliste.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Exporterlaliste.UseVisualStyleBackColor = false;
            this.Exporterlaliste.Click += new System.EventHandler(this.Exporterlaliste_Click);
            // 
            // lbl_heure
            // 
            this.lbl_heure.Font = new System.Drawing.Font("Microsoft YaHei", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_heure.ForeColor = System.Drawing.Color.Purple;
            this.lbl_heure.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lbl_heure.Location = new System.Drawing.Point(816, 13);
            this.lbl_heure.Name = "lbl_heure";
            this.lbl_heure.Size = new System.Drawing.Size(177, 69);
            this.lbl_heure.TabIndex = 5;
            this.lbl_heure.Text = "00:00:00";
            this.lbl_heure.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lbl_heure.Click += new System.EventHandler(this.lbl_heure_Click);
            // 
            // timer5
            // 
            this.timer5.Enabled = true;
            this.timer5.Interval = 1000;
            this.timer5.Tick += new System.EventHandler(this.timer5_Tick);
            // 
            // btnQuitter
            // 
            this.btnQuitter.BackColor = System.Drawing.Color.White;
            this.btnQuitter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitter.ForeColor = System.Drawing.Color.Purple;
            this.btnQuitter.Image = ((System.Drawing.Image)(resources.GetObject("btnQuitter.Image")));
            this.btnQuitter.ImageAlign = System.Drawing.ContentAlignment.TopRight;
            this.btnQuitter.Location = new System.Drawing.Point(3, 102);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(261, 74);
            this.btnQuitter.TabIndex = 6;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnQuitter.UseVisualStyleBackColor = false;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnhistory
            // 
            this.btnhistory.BackColor = System.Drawing.Color.White;
            this.btnhistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhistory.ForeColor = System.Drawing.Color.Purple;
            this.btnhistory.Image = ((System.Drawing.Image)(resources.GetObject("btnhistory.Image")));
            this.btnhistory.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnhistory.Location = new System.Drawing.Point(8, 199);
            this.btnhistory.Name = "btnhistory";
            this.btnhistory.Size = new System.Drawing.Size(256, 81);
            this.btnhistory.TabIndex = 7;
            this.btnhistory.Text = "history";
            this.btnhistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnhistory.UseVisualStyleBackColor = false;
            this.btnhistory.Click += new System.EventHandler(this.btnhistory_Click);
            // 
            // btnajouter
            // 
            this.btnajouter.BackColor = System.Drawing.Color.White;
            this.btnajouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnajouter.ForeColor = System.Drawing.Color.Purple;
            this.btnajouter.Image = ((System.Drawing.Image)(resources.GetObject("btnajouter.Image")));
            this.btnajouter.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnajouter.Location = new System.Drawing.Point(20, 8);
            this.btnajouter.Name = "btnajouter";
            this.btnajouter.Size = new System.Drawing.Size(226, 73);
            this.btnajouter.TabIndex = 1;
            this.btnajouter.Text = "ajouter";
            this.btnajouter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnajouter.UseVisualStyleBackColor = false;
            this.btnajouter.Click += new System.EventHandler(this.btnajouter_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Silver;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnajouter);
            this.panel1.Controls.Add(this.btnmodifier);
            this.panel1.Controls.Add(this.btnsuprimmer);
            this.panel1.Location = new System.Drawing.Point(24, 279);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(279, 312);
            this.panel1.TabIndex = 9;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.Exporterlaliste);
            this.panel2.Controls.Add(this.btnQuitter);
            this.panel2.Controls.Add(this.btnhistory);
            this.panel2.Location = new System.Drawing.Point(727, 279);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(271, 312);
            this.panel2.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Purple;
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.button1.Location = new System.Drawing.Point(-2, 0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(274, 94);
            this.button1.TabIndex = 11;
            this.button1.Text = "cabinet medecien";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.Location = new System.Drawing.Point(345, 279);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(349, 306);
            this.panel3.TabIndex = 12;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(1100, 714);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lbl_heure);
            this.Controls.Add(this.dataGridView1);
            this.ForeColor = System.Drawing.Color.Fuchsia;
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prénom;
        private System.Windows.Forms.DataGridViewTextBoxColumn TEL;
        private System.Windows.Forms.DataGridViewTextBoxColumn Genre;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateNaissance;
        private System.Windows.Forms.DataGridViewTextBoxColumn Adresse;
        private System.Windows.Forms.Button btnajouter;
        private System.Windows.Forms.Button btnmodifier;
        private System.Windows.Forms.Button btnsuprimmer;
        private System.Windows.Forms.Button Exporterlaliste;
        private System.Windows.Forms.Label lbl_heure;
        private System.Windows.Forms.Timer timer5;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnhistory;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel3;
    }
}

