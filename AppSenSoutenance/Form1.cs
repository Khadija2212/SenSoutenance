using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppSenSoutenance
{
    public partial class frmconnexion : Form
    {
        
        public frmconnexion()
        {
            InitializeComponent();
        }

        private void btnConnecter_Click(object sender, EventArgs e)
        
        {
           /* string hash = db.Utilisateur.Where(a => a.login == txtIdentifiant.Text).FirstOrDefault().Password;
            using (MD5 md5Hash = MD5.Create())
            {
                if (Shared.Crypted.VerifyMd5Hash(md5Hash, txtMotdepasse.Text, hash))
                {
                    MessageBox.Show("The hashes are the same.");
                }
                else
                {
                    MessageBox.Show("The hashes are not same.");
                }
            }*/
        
        frmMDI f = new frmMDI();
            f.profil="Admin";
            f.Show();
            this.Hide();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
