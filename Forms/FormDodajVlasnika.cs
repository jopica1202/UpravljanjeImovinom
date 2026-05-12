using UpravljanjeImovinom.Data;
using UpravljanjeImovinom.Models;

namespace UpravljanjeImovinom.Forms
{
    public partial class FormDodajVlasnika : Form
    {
        private readonly Vlasnik? _postojeci;

        public FormDodajVlasnika(Vlasnik? postojeci)
        {
            _postojeci = postojeci;
            InitializeComponent();
            if (postojeci != null)
            {
                this.Text = "Izmeni vlasnika";
                lblNaslov.Text = "✏️  Izmena vlasnika";
                txtIme.Text = postojeci.Ime;
                txtPrezime.Text = postojeci.Prezime;
                txtEmail.Text = postojeci.Email;
                chkPromeniLozinku.Visible = true;
                txtLozinka.Enabled = false;
            }
            else
            {
                chkPromeniLozinku.Visible = false;
                txtLozinka.Enabled = true;
            }
        }

        private void chkPromeniLozinku_CheckedChanged(object sender, EventArgs e)
        {
            txtLozinka.Enabled = chkPromeniLozinku.Checked;
        }

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            lblGreska.Text = "";
            if (string.IsNullOrWhiteSpace(txtIme.Text) || string.IsNullOrWhiteSpace(txtPrezime.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblGreska.Text = "Sva polja su obavezna.";
                return;
            }
            bool edit = _postojeci != null;
            bool promeniLoz = !edit || chkPromeniLozinku.Checked;
            if (promeniLoz && string.IsNullOrWhiteSpace(txtLozinka.Text))
            {
                lblGreska.Text = "Unesite lozinku.";
                return;
            }
            try
            {
                var v = new Vlasnik
                {
                    Id = _postojeci?.Id ?? 0,
                    Ime = txtIme.Text.Trim(),
                    Prezime = txtPrezime.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Lozinka = txtLozinka.Text
                };
                if (edit) Repository.IzmeniVlasnika(v, promeniLoz);
                else Repository.DodajVlasnika(v);
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                lblGreska.Text = "Greška: " + ex.Message;
            }
        }

        private void btnOtkazi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
