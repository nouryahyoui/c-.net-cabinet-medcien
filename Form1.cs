using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace cabinetmedcien
{
    public partial class Form1 : Form
    {
        string myConnectionString = "server=127.0.0.1;uid=root;pwd=;database=cabinetmedecin";
        public Form1()
        {
            InitializeComponent();
        }
        public void charger_Liste_patient()
        {
            
            dataGridView1.Rows.Clear();

            
            string sql = "SELECT * FROM patient";

            
            MySqlConnection connect = new MySqlConnection(myConnectionString);
            MySqlCommand cmd = new MySqlCommand(sql, connect);

            try
            {
                connect.Open();
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    
                    string[] row = new string[] {
                reader["ID_Client"].ToString(),
                reader["Nom"].ToString(),
                reader["Prenom"].ToString(),
                reader["TEL"].ToString(),
                reader["Genre"].ToString(),
                Convert.ToDateTime(reader["Date_Naissance"]).ToShortDateString(),
                reader["Adresse"].ToString()
            };
                    dataGridView1.Rows.Add(row);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally
            {
                connect.Close();
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            charger_Liste_patient();
           
        
            
            lbl_heure.Text = DateTime.Now.ToString("HH:mm:ss");

            
            charger_Liste_patient();
        }
        

        private void btnsuprimmer_Click(object sender, EventArgs e)
        {
            if (dataGridView1.RowCount == 0)
                return;
            int lignecourrant = dataGridView1.CurrentRow.Index;

            string idPatient = dataGridView1.Rows[lignecourrant].Cells[0].Value.ToString();
            string nomPatient = dataGridView1.Rows[lignecourrant].Cells[1].Value.ToString();

            if (MessageBox.Show("Voulez Vous Vraiment supprimer ce patient : " + nomPatient, "delete user", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                
                string txtinsert;
                
                txtinsert = "DELETE FROM patient WHERE patient.ID_Client =" + idPatient;
                try
                {
                    MySqlConnection connMysql = new MySqlConnection(myConnectionString);
                    connMysql.Open();
                    
                    MySqlCommand Mysqlcmd;
                    Mysqlcmd = new MySqlCommand(txtinsert, connMysql);
                    Mysqlcmd.ExecuteNonQuery();
                    connMysql.Close();
                    MessageBox.Show("Patient Supprimer avec succée");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            charger_Liste_patient();
        }

        private void btnajouter_Click(object sender, EventArgs e)
        {
            Form2 frmAjouter = new Form2();
            frmAjouter.ShowDialog();
            charger_Liste_patient();
        }

        private void btnmodifier_Click(object sender, EventArgs e)
        {
            
        
            Form3 frm_modif = new Form3();
            int lignecourrant;
            string id, nom, prenom, tel, genre, date_naiss, adresse;

            if (dataGridView1.RowCount == 0)
                return;

            lignecourrant = dataGridView1.CurrentRow.Index;

            id = dataGridView1.Rows[lignecourrant].Cells[0].Value.ToString();
            nom = dataGridView1.Rows[lignecourrant].Cells[1].Value.ToString();
            prenom = dataGridView1.Rows[lignecourrant].Cells[2].Value.ToString();
            tel = dataGridView1.Rows[lignecourrant].Cells[3].Value.ToString();
            genre = dataGridView1.Rows[lignecourrant].Cells[4].Value.ToString();
            date_naiss = dataGridView1.Rows[lignecourrant].Cells[5].Value.ToString();
            adresse = dataGridView1.Rows[lignecourrant].Cells[6].Value.ToString();
            frm_modif.id_patient = dataGridView1.Rows[lignecourrant].Cells[0].Value.ToString();

            frm_modif.txt_nom_patient.Text = nom;
            frm_modif.txt_prenom_patient.Text = prenom;
            frm_modif.txt_TEL_patient.Text = tel;
            frm_modif.cmb_genre.Text = genre;
            frm_modif.dtp_naissance.Text = date_naiss;
            frm_modif.txt_adresse_patient.Text = adresse;

            

            frm_modif.ShowDialog();
            charger_Liste_patient();
        }

        private void Exporterlaliste_Click(object sender, EventArgs e)
        
            
        {
            
            string filePath = "liste_patients.txt";

            try
            {
                
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    
                    writer.WriteLine("ID | Nom | Prenom | TEL | Genre | Date Naissance | Adresse");
                    writer.WriteLine("------------------------------------------------------------");

                   
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        
                        if (!row.IsNewRow)
                        {
                            
                            string ligne = row.Cells[0].Value.ToString() + " | " +
                                           row.Cells[1].Value.ToString() + " | " +
                                           row.Cells[2].Value.ToString() + " | " +
                                           row.Cells[3].Value.ToString() + " | " +
                                           row.Cells[4].Value.ToString() + " | " +
                                           row.Cells[5].Value.ToString() + " | " +
                                           row.Cells[6].Value.ToString();

                            
                            writer.WriteLine(ligne);
                        }
                    }
                }
                
                MessageBox.Show("La liste a été enregistrée avec succès dans : " + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message);
            }
        }

        private void timer5_Tick(object sender, EventArgs e)
        
            
        {
            
            lbl_heure.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }
        

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        
            
        {
            DialogResult res = MessageBox.Show("Voulez-vous vraiment quitter l'application ?",
                                              "Confirmation",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (res == DialogResult.No)
            {
                e.Cancel = true; 
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnhistory_Click(object sender, EventArgs e)
        {

            Form4 frm = new Form4();
            frm.idPatient = dataGridView1.CurrentRow.Cells[0].Value.ToString();


            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void lbl_heure_Click(object sender, EventArgs e)
        {

        }
    }
    }
    
    
    
    


