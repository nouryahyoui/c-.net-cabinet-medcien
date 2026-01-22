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
    public partial class Form3 : Form
    {
        public string id_patient;
        string myConnectionString = "server=127.0.0.1;uid=root;pwd=;database=cabinetmedecin";
        public Form3()
        {
            InitializeComponent();
        }

        private void btnajouter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_nom_patient.Text) || string.IsNullOrEmpty(txt_prenom_patient.Text) || string.IsNullOrEmpty(txt_TEL_patient.Text))
            {
                if (string.IsNullOrEmpty(txt_nom_patient.Text) || string.IsNullOrEmpty(txt_prenom_patient.Text) || string.IsNullOrEmpty(txt_TEL_patient.Text))
                {
                    MessageBox.Show("Veuillez remplir les champs obligatoires (Nom, Prénom, TEL) !");
                    return;
                    MessageBox.Show("Veuillez remplir les champs obligatoires (Nom, Prénom, TEL) !");
                    return;
                    if (txt_TEL_patient.Text.Length > 8)
                    {
                        MessageBox.Show("Le numéro de téléphone ne doit pas dépasser 8 chiffres !");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(txt_nom_patient.Text) || string.IsNullOrWhiteSpace(txt_prenom_patient.Text))
                    {
                        MessageBox.Show("Le nom et le prénom sont obligatoires pour la mise à jour !");
                        return;
                    }
                    if (!Regex.IsMatch(txt_nom_patient.Text, @"^[a-zA-Z\s]+$"))
                    {
                        MessageBox.Show("Le nom ne doit contenir que des lettres !");
                        return;
                    }

                    string txtsql = "update patient set Nom = '" + txt_nom_patient.Text +
                        "', Prenom='" + txt_prenom_patient.Text +
                        "', TEL=" + txt_TEL_patient.Text +
                        ", Genre='" + cmb_genre.Text +
                        "', Date_Naissance='" + dtp_naissance.Value.ToString("yyyy-MM-dd") +
                        "', Adresse='" + txt_adresse_patient.Text +
                       "' WHERE ID_Client = " + id_patient;

                    try
                    {
                        MySqlConnection connMysql = new MySqlConnection(myConnectionString);
                        connMysql.Open();

                        MySqlCommand Mysqlcmd;
                        Mysqlcmd = new MySqlCommand(txtsql, connMysql);
                        Mysqlcmd.ExecuteNonQuery();
                        connMysql.Close();
                        MessageBox.Show("modification etablie avec succée");
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
        

        private void Form3_Load(object sender, EventArgs e)
        {
            cmb_genre.Items.Clear();
            cmb_genre.Items.Add("Homme");
            cmb_genre.Items.Add("Femme");
            cmb_genre.SelectedIndex = 0;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
        
    

