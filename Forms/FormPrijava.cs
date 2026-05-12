using UpravljanjeImovinom.Data;
using UpravljanjeImovinom.Models;

namespace UpravljanjeImovinom.Forms
{
    public partial class FormPrijava : Form
    {
        public Vlasnik? PrijavljeniVlasnik { get; private set; }

        public FormPrijava()
        {
            InitializeComponent();
        }

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            lblGreska.Text = "";
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtLozinka.Text))
            {
                lblGreska.Text = "Unesite email i lozinku.";
                return;
            }
            try
            {
                var v = Repository.Login(txtEmail.Text.Trim(), txtLozinka.Text);
                if (v == null)
                {
                    lblGreska.Text = "Pogrešan email ili lozinka.";
                    return;
                }
                PrijavljeniVlasnik = v;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblGreska.Text = "Greška: " + ex.Message;
            }
        }

        private void btnRegistracija_Click(object sender, EventArgs e)
        {
            var f = new FormDodajVlasnika(null);
            if (f.ShowDialog() == DialogResult.OK)
            {
                lblGreska.ForeColor = Color.Green;
                lblGreska.Text = "Nalog kreiran! Možete se prijaviti.";
            }
        }
    }
}
