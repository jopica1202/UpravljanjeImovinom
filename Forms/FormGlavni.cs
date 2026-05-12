using UpravljanjeImovinom.Data;
using UpravljanjeImovinom.Models;

namespace UpravljanjeImovinom.Forms
{
    public partial class FormGlavni : Form
    {
        private readonly Vlasnik _vlasnik;

        public FormGlavni(Vlasnik vlasnik)
        {
            _vlasnik = vlasnik;
            InitializeComponent();
            lblKorisnik.Text = vlasnik.PunoIme;
            lblEmail.Text = vlasnik.Email;
            this.Text = $"Upravljanje Imovinom – {vlasnik.PunoIme}";
            UcitajSveTabove();
        }

        private void NavBtn_Click(object sender, EventArgs e)
        {
            if (sender == btnNavImovina) SelectTab(0);
            else if (sender == btnNavVlasnici) SelectTab(1);
            else if (sender == btnNavPorezi) SelectTab(2);
        }

        private void SelectTab(int idx)
        {
            tabControl.SelectedIndex = idx;
            foreach (var btn in new[] { btnNavImovina, btnNavVlasnici, btnNavPorezi })
            {
                btn.BackColor = Color.Transparent;
                btn.ForeColor = Color.FromArgb(148, 163, 184);
            }
            var selected = idx == 0 ? btnNavImovina : idx == 1 ? btnNavVlasnici : btnNavPorezi;
            selected.BackColor = Color.FromArgb(37, 99, 235);
            selected.ForeColor = Color.White;
        }

        private void btnOdjava_Click(object sender, EventArgs e) => this.Close();

        // ── IMOVINA ────────────────────────────────────────────────
        private void btnDodajImovinu_Click(object sender, EventArgs e)
        {
            var f = new FormDodajImovinu(null, _vlasnik.Id);
            if (f.ShowDialog() == DialogResult.OK) UcitajImovinu();
        }

        private void btnIzmeniImovinu_Click(object sender, EventArgs e)
        {
            if (gridImovina.SelectedRows.Count == 0) { Info("Izaberite imovinu."); return; }
            var id = (int)gridImovina.SelectedRows[0].Cells["Id"].Value;
            var im = Repository.GetImovinaVlasnika(_vlasnik.Id).FirstOrDefault(x => x.Id == id);
            if (im == null) return;
            var f = new FormDodajImovinu(im, _vlasnik.Id);
            if (f.ShowDialog() == DialogResult.OK) UcitajImovinu();
        }

        private void btnObrisiImovinu_Click(object sender, EventArgs e)
        {
            if (gridImovina.SelectedRows.Count == 0) { Info("Izaberite imovinu."); return; }
            var adr = gridImovina.SelectedRows[0].Cells["Adresa"].Value?.ToString();
            if (MessageBox.Show($"Obrisati imovinu:\n{adr}?", "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Repository.ObrisiImovinu((int)gridImovina.SelectedRows[0].Cells["Id"].Value);
                UcitajImovinu();
            }
        }

        private void btnOsveziImovinu_Click(object sender, EventArgs e) => UcitajImovinu();

        // ── VLASNICI ───────────────────────────────────────────────
        private void btnDodajVlasnika_Click(object sender, EventArgs e)
        {
            var f = new FormDodajVlasnika(null);
            if (f.ShowDialog() == DialogResult.OK) UcitajVlasnike();
        }

        private void btnIzmeniVlasnika_Click(object sender, EventArgs e)
        {
            if (gridVlasnici.SelectedRows.Count == 0) { Info("Izaberite vlasnika."); return; }
            var id = (int)gridVlasnici.SelectedRows[0].Cells["Id"].Value;
            var v = Repository.GetVlasnici().FirstOrDefault(x => x.Id == id);
            if (v == null) return;
            var f = new FormDodajVlasnika(v);
            if (f.ShowDialog() == DialogResult.OK) UcitajVlasnike();
        }

        private void btnObrisiVlasnika_Click(object sender, EventArgs e)
        {
            if (gridVlasnici.SelectedRows.Count == 0) { Info("Izaberite vlasnika."); return; }
            var ime = gridVlasnici.SelectedRows[0].Cells["PunoIme"].Value?.ToString();
            if (MessageBox.Show($"Obrisati vlasnika: {ime}?", "Potvrda", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    Repository.ObrisiVlasnika((int)gridVlasnici.SelectedRows[0].Cells["Id"].Value);
                    UcitajVlasnike();
                }
                catch
                {
                    MessageBox.Show("Nije moguće obrisati – vlasnik ima imovinu.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ── DATA ───────────────────────────────────────────────────
        private void UcitajSveTabove() { UcitajImovinu(); UcitajVlasnike(); UcitajPoreze(); }

        private void UcitajImovinu()
        {
            var lista = Repository.GetImovinaVlasnika(_vlasnik.Id);
            gridImovina.DataSource = lista.Select(i => new
            {
                i.Id, Adresa = i.Adresa, Tip = i.NazivTipa, Grad = i.NazivGrada,
                Zona = i.NazivZone,
                Površina = i.Povrsina.ToString("N2") + " m²",
                CenaPoM2 = i.CenaPoKvadratu.ToString("N2") + " RSD",
                UkupnaVrednost = i.UkupnaVrednost.ToString("N2") + " RSD"
            }).ToList();
            if (gridImovina.Columns.Contains("Id")) gridImovina.Columns["Id"]!.Visible = false;
        }

        private void UcitajVlasnike()
        {
            var lista = Repository.GetVlasnici();
            gridVlasnici.DataSource = lista.Select(v => new
            {
                v.Id, PunoIme = v.PunoIme, v.Email
            }).ToList();
            if (gridVlasnici.Columns.Contains("Id")) gridVlasnici.Columns["Id"]!.Visible = false;
        }

        private void UcitajPoreze()
        {
            var lista = Repository.GetImovinaVlasnika(_vlasnik.Id);
            decimal ukV = 0, ukP = 0;
            gridPorezi.DataSource = lista.Select(i =>
            {
                ukV += i.UkupnaVrednost; ukP += i.GodisnjiPorez;
                return new
                {
                    i.Id, Adresa = i.Adresa, Tip = i.NazivTipa, Grad = i.NazivGrada,
                    PoreskaStopa = i.PoreskaStopa.ToString("N2") + "%",
                    UkupnaVrednost = i.UkupnaVrednost.ToString("N2") + " RSD",
                    GodisnjiPorez = i.GodisnjiPorez.ToString("N2") + " RSD"
                };
            }).ToList();
            if (gridPorezi.Columns.Contains("Id")) gridPorezi.Columns["Id"]!.Visible = false;
            lblUkupnoVrednost.Text = ukV.ToString("N2") + " RSD";
            lblUkupnoPorez.Text = ukP.ToString("N2") + " RSD";
        }

        private void Info(string msg) =>
            MessageBox.Show(msg, "Napomena", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
