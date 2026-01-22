using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace cabinetmedcien
{
    public partial class Form4 : Form
    {
        public string idPatient;
        public Form4()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        
        
       

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            {
                
                if (string.IsNullOrWhiteSpace(txt_diagnostic.Text) || string.IsNullOrWhiteSpace(txt_traitement.Text))
                {
                    MessageBox.Show("S'il vous plaît, montrer  Diagnostic ou  Traitement.");
                    return;
                }

                
                string dossierHistorique = Path.Combine(Application.StartupPath, "Historiques");

                try
                {
                   
                    if (!Directory.Exists(dossierHistorique))
                    {
                        Directory.CreateDirectory(dossierHistorique);
                    }

                    
                    string cheminFichier = Path.Combine(dossierHistorique, idPatient + ".txt");


                    using (StreamWriter sw = new StreamWriter(cheminFichier, true))
                    {
                        sw.WriteLine("Date : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                        sw.WriteLine("Diagnostic : " + txt_diagnostic.Text.Trim());
                        sw.WriteLine("Traitement : " + txt_traitement.Text.Trim());
                        sw.WriteLine("------------------------------------------");
                    }

                    MessageBox.Show("Consultation enregistrée avec succès !");


                    txt_diagnostic.Clear();
                    txt_traitement.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Mochkla fil fichier: " + ex.Message);
                }
            
        }
    }
    }
}
