using AppSenSoutenance.Models;
using AppSenSoutenance.Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppSenSoutenance.Parametre
{
    public partial class frmSession : Form
    {
        public frmSession()
        {
            InitializeComponent();
        }
        bdsensoutenanceContext db = new bdsensoutenanceContext();
        FillerList filler = new FillerList();

        private void frmSession_Load(object sender, EventArgs e)
        {
            
            Effacer();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            Session session = new Session();
            session.LibelleSession = txtSession.Text;
            session.IdAnneeAcademique = int.Parse(cbbAnneeAcademique.SelectedValue.ToString());
            db.Sessions.Add(session);
            db.SaveChanges();
            Effacer();
        }
        private void Effacer()
        {
            txtSession.Clear();
            cbbAnneeAcademique.SelectedValue="";
            dgSession.DataSource = db.Sessions.ToList();
            cbbAnneeAcademique.DataSource = filler.fillAnneeAcademique();
            cbbAnneeAcademique.DisplayMember = "Text";
            cbbAnneeAcademique.ValueMember = "Value";
            dgSession.DataSource = db.Sessions.ToList();
            txtSession.Focus();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            int ? id = int.Parse(dgSession.CurrentRow.Cells[0].Value.ToString());
            Session session = db.Sessions.Find(id);
            txtSession.Text = session.LibelleSession;
            cbbAnneeAcademique.SelectedValue = session.IdAnneeAcademique;

        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            int ? id = int.Parse(dgSession.CurrentRow.Cells[0].Value.ToString());
            Session session = db.Sessions.Find(id);
            session.LibelleSession = txtSession.Text;
            session.IdAnneeAcademique = (int?)cbbAnneeAcademique.SelectedValue;
            db.SaveChanges();
            Effacer();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int ? id = int.Parse(dgSession.CurrentRow.Cells[0].Value.ToString());
            Session session = db.Sessions.Find(id);
            db.Sessions.Remove(session);
            db.SaveChanges();
            Effacer();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var liste = db.Sessions.ToList();
            if(!string.IsNullOrEmpty(txtRSession.Text))
            {
                liste = liste.Where(s => s.LibelleSession.ToLower().Contains(txtRSession.Text)).ToList();
            }
            if(txtRAnneeAcademique.Text!="")
            {
                liste = liste.Where(s => s.IdAnneeAcademique == int.Parse(txtRAnneeAcademique.Text)).ToList();
            }
            dgSession.DataSource = liste;
        }
    }
}
