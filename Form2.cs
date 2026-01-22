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
using System.Text.RegularExpressions;

namespace cabinetmedcien
{
    public partial class Form2 : Form
    {
        string myConnectionString = "server=127.0.0.1;uid=root;pwd=;database=cabinetmedecin";
        MySqlConnection connMysql;

        public Form2()
        {
            InitializeComponent();
        }

        private void btnajouter_Click(object sender, EventArgs e)
        {
            

            
            if (string.IsNullOrEmpty(txt_nom_patient.Text) || string.IsNullOrEmpty(txt_prenom_patient.Text) || string.IsNullOrEmpty(txt_TEL_patient.Text))
            {
                MessageBox.Show("Veuillez remplir les champs obligatoires (Nom, Prénom, TEL) !");
                return;
            }

            
            if (txt_nom_patient.Text.Length > 15 || txt_prenom_patient.Text.Length > 15)            {
                MessageBox.Show("Le Nom et le Prénom ne doivent pas dépasser 15 caractères !");
                return;
            }

            
            int tel;
            if (!int.TryParse(txt_TEL_patient.Text, out tel) || txt_TEL_patient.Text.Length > 8)
            {
                MessageBox.Show("Le téléphone doit être un nombre de 8 chiffres maximum !");
                return;
            }


            
            if (string.IsNullOrWhiteSpace(txt_adresse_patient.Text))
            {
                MessageBox.Show("L'adresse est obligatoire !");
                txt_adresse_patient.Focus(); 
                return;
            }
            if (cmb_genre.SelectedIndex == -1 || cmb_genre.Text == "")
            {
                MessageBox.Show("Veuillez sélectionner le genre du patient !");
                return;
            }

            if (txt_adresse_patient.Text.Length > 255)
            {
                MessageBox.Show("L'adresse ne doit pas dépasser 255 caractères !");
                return;
            }
            if (dtp_naissance.Value > DateTime.Now)
            {
                MessageBox.Show("La date de naissance ne peut pas être dans le futur !");
                return;
            }
            if (!Regex.IsMatch(txt_nom_patient.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("Le nom ne doit contenir que des lettres !");
                return;
            }
            

            string txtinsert = "INSERT INTO patient (Nom, Prenom, TEL, Genre, Date_Naissance, Adresse) VALUES ('" +
                txt_nom_patient.Text + "','" +
                txt_prenom_patient.Text + "'," +
                txt_TEL_patient.Text + ",'" +
                cmb_genre.Text + "','" +
                dtp_naissance.Value.ToString("yyyy-MM-dd") + "','" +
                txt_adresse_patient.Text + "')";

            try
            {
                connMysql = new MySqlConnection(myConnectionString);
                connMysql.Open();

                MySqlCommand Mysqlcmd = new MySqlCommand(txtinsert, connMysql);
                Mysqlcmd.ExecuteNonQuery();

                connMysql.Close();
                MessageBox.Show("Ajout du patient terminé avec succès");

                
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            
            cmb_genre.Items.Clear();
            cmb_genre.Items.Add("Homme");
            cmb_genre.Items.Add("Femme");
            cmb_genre.SelectedIndex = 0;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void btnajouter_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private void txt_TEL_patient_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}