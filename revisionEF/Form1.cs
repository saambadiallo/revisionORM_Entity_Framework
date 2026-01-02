using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace revisionEF
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            affichage();
           
        }

        public List<Personne> list = new List<Personne>();
        public ClasseConnexion c = new ClasseConnexion();

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            
            string Nom = this.txtNom.Text;
            string Prenom = this.txtPrenom.Text;
            int Age = int.Parse(this.txtAge.Text);

            var personne = new Personne
            {
                nom = Nom,
                prenom = Prenom,
                age = Age
            };

            c.Personne.Add(personne);
            c.SaveChanges();
            this.dgvAffichage.DataSource = null;
            //this.dgvAffichage.DataSource = this.list;
            affichage();

        }
        
        public void affichage()
        {
            this.list.Clear();
            var etudiants = c.Personne.ToList();
            this.list.AddRange(etudiants);

            this.dgvAffichage.DataSource = null;
            this.dgvAffichage.DataSource = this.list;

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
           
            Personne p = this.dgvAffichage.CurrentRow.DataBoundItem as Personne;
            if (p != null)
            {
                DialogResult dr = MessageBox.Show("vous etes sur de vouloir supprimer", "Personne",MessageBoxButtons.YesNo,MessageBoxIcon.Warning);
                if ( dr == DialogResult.Yes)
                {
                    c.Personne.Remove(p);
                    c.SaveChanges();
                    affichage();

                }
            } else { MessageBox.Show("Aucune ligne Selectionée", "Personne")/* MessageBoxIcon.Information)*/; }

        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            Personne p = this.dgvAffichage.CurrentRow.DataBoundItem as Personne;
            if (p != null)
            {
                this.txtNom.Text = p.nom;
                this.txtPrenom.Text = p.prenom;
                this.txtAge.Text = p.age.ToString();
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            Personne p = this.dgvAffichage.CurrentRow.DataBoundItem as Personne;
            if (p != null)
            {
                p.nom = this.txtNom.Text;
                p.prenom = this.txtPrenom.Text;
                p.age = int.Parse(this.txtAge.Text);
                c.SaveChanges() ;
                affichage() ;
            }
        }
    }
}
