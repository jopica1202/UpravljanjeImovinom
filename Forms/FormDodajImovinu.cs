using UpravljanjeImovinom.Data;
using UpravljanjeImovinom.Models;

namespace UpravljanjeImovinom.Forms
{
    public partial class FormDodajImovinu : Form
    {
        private readonly Imovina? _postojeca;
        private readonly int _vlasnikId;

        public FormDodajImovinu(Imovina? postojeca, int vlasnikId)
        {
            _postojeca = postojeca;
            _vlasnikId = vlasnikId;
            InitializeComponent();
            UcitajCene();
            if (postojeca != null)
            {
                this.Text = "Izmeni imovinu";
                lblNaslov.Text = "✏️  Izmena imovine";
                txtAdresa.Text = postojeca.Adresa;
                txtPovrsina.Text = postojeca.Povrsina.ToString("F2");
                foreach (CenaKvadrata item in cboCena.Items)
                    if (item.Id == postojeca.CenaId) { cboCena.SelectedItem = item; break; }
            }
        }

        private void UcitajCene()
        {
            var cene = Repository.GetCene();
            cboCena.DataSource = cene;
            cboCena.DisplayMember = "ToString";
            cboCena.ValueMember = "Id";
        }

        private void AzurirajPreview()
        {
            if (cboCena.SelectedItem is CenaKvadrata c &&
                decimal.TryParse(txtPovrsina.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal pov) && pov > 0)
            {
                decimal vrednost = pov * c.Cena;
                lblPreview.Text = $"Cena/m²: {c.Cena:N2} RSD   |   Površina: {pov:N2} m²\nProcenjena vrednost: {vrednost:N2} RSD";
                lblPreview.ForeColor = Color.FromArgb(17, 24, 39);
            }
            else
            {
                lblPreview.Text = "Izaberite tip i unesite površinu za preračun...";
                lblPreview.ForeColor = Color.FromArgb(107, 114, 128);
            }
        }

        private void txtPovrsina_TextChanged(object sender, EventArgs e) => AzurirajPreview();
        private void cboCena_SelectedIndexChanged(object sender, EventArgs e) => AzurirajPreview();

        private void btnSacuvaj_Click(object sender, EventArgs e)
        {
            lblGreska.Text = "";
            if (string.IsNullOrWhiteSpace(txtAdresa.Text))
            { lblGreska.Text = "Unesite adresu."; return; }
            if (!decimal.TryParse(txtPovrsina.Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out decimal pov) || pov <= 0)
            { lblGreska.Text = "Unesite ispravnu površinu."; return; }
            if (cboCena.SelectedItem == null)
            { lblGreska.Text = "Izaberite tip i zonu."; return; }
            try
            {
                var im = new Imovina
                {
                    Id = _postojeca?.Id ?? 0,
                    VlasnikId = _vlasnikId,
                    Adresa = txtAdresa.Text.Trim(),
                    Povrsina = pov,
                    CenaId = ((CenaKvadrata)cboCena.SelectedItem).Id
                };
                if (_postojeca != null) Repository.IzmeniImovinu(im);
                else Repository.DodajImovinu(im);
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
