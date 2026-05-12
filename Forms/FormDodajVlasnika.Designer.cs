namespace UpravljanjeImovinom.Forms
{
    partial class FormDodajVlasnika
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            lblNaslov = new Label();
            lblImeL = new Label();
            txtIme = new TextBox();
            lblPrezimeL = new Label();
            txtPrezime = new TextBox();
            lblEmailL = new Label();
            txtEmail = new TextBox();
            chkPromeniLozinku = new CheckBox();
            lblLozinkaL = new Label();
            txtLozinka = new TextBox();
            lblGreska = new Label();
            pnlButtons = new Panel();
            btnSacuvaj = new Button();
            btnOtkazi = new Button();

            pnlCard.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblGreska);
            pnlCard.Controls.Add(txtLozinka);
            pnlCard.Controls.Add(lblLozinkaL);
            pnlCard.Controls.Add(chkPromeniLozinku);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(lblEmailL);
            pnlCard.Controls.Add(txtPrezime);
            pnlCard.Controls.Add(lblPrezimeL);
            pnlCard.Controls.Add(txtIme);
            pnlCard.Controls.Add(lblImeL);
            pnlCard.Controls.Add(lblNaslov);
            pnlCard.Location = new Point(20, 20);
            pnlCard.Size = new Size(360, 330);

            // lblNaslov
            lblNaslov.AutoSize = true;
            lblNaslov.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.FromArgb(17, 24, 39);
            lblNaslov.Location = new Point(12, 12);
            lblNaslov.Text = "➕  Novi vlasnik";

            // lblImeL
            lblImeL.AutoSize = true;
            lblImeL.Font = new Font("Segoe UI", 9.5F);
            lblImeL.Location = new Point(12, 50);
            lblImeL.Text = "Ime";

            // txtIme
            txtIme.BackColor = Color.FromArgb(249, 250, 251);
            txtIme.BorderStyle = BorderStyle.FixedSingle;
            txtIme.Font = new Font("Segoe UI", 9.5F);
            txtIme.Location = new Point(12, 70);
            txtIme.Size = new Size(334, 23);

            // lblPrezimeL
            lblPrezimeL.AutoSize = true;
            lblPrezimeL.Font = new Font("Segoe UI", 9.5F);
            lblPrezimeL.Location = new Point(12, 106);
            lblPrezimeL.Text = "Prezime";

            // txtPrezime
            txtPrezime.BackColor = Color.FromArgb(249, 250, 251);
            txtPrezime.BorderStyle = BorderStyle.FixedSingle;
            txtPrezime.Font = new Font("Segoe UI", 9.5F);
            txtPrezime.Location = new Point(12, 126);
            txtPrezime.Size = new Size(334, 23);

            // lblEmailL
            lblEmailL.AutoSize = true;
            lblEmailL.Font = new Font("Segoe UI", 9.5F);
            lblEmailL.Location = new Point(12, 162);
            lblEmailL.Text = "Email";

            // txtEmail
            txtEmail.BackColor = Color.FromArgb(249, 250, 251);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Location = new Point(12, 182);
            txtEmail.Size = new Size(334, 23);

            // chkPromeniLozinku
            chkPromeniLozinku.AutoSize = true;
            chkPromeniLozinku.Font = new Font("Segoe UI", 9.5F);
            chkPromeniLozinku.ForeColor = Color.FromArgb(107, 114, 128);
            chkPromeniLozinku.Location = new Point(12, 218);
            chkPromeniLozinku.Text = "Promeni lozinku";
            chkPromeniLozinku.CheckedChanged += chkPromeniLozinku_CheckedChanged;

            // lblLozinkaL
            lblLozinkaL.AutoSize = true;
            lblLozinkaL.Font = new Font("Segoe UI", 9.5F);
            lblLozinkaL.Location = new Point(12, 218);
            lblLozinkaL.Text = "Lozinka";

            // txtLozinka
            txtLozinka.BackColor = Color.FromArgb(249, 250, 251);
            txtLozinka.BorderStyle = BorderStyle.FixedSingle;
            txtLozinka.Font = new Font("Segoe UI", 9.5F);
            txtLozinka.Location = new Point(12, 238);
            txtLozinka.PasswordChar = '●';
            txtLozinka.Size = new Size(334, 23);

            // lblGreska
            lblGreska.AutoSize = true;
            lblGreska.Font = new Font("Segoe UI", 8.5F);
            lblGreska.ForeColor = Color.FromArgb(220, 38, 38);
            lblGreska.Location = new Point(12, 272);
            lblGreska.Text = "";

            // pnlButtons
            pnlButtons.BackColor = Color.FromArgb(245, 247, 250);
            pnlButtons.Controls.Add(btnOtkazi);
            pnlButtons.Controls.Add(btnSacuvaj);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Height = 56;
            pnlButtons.Padding = new Padding(16, 10, 16, 10);

            // btnSacuvaj
            btnSacuvaj.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSacuvaj.BackColor = Color.FromArgb(22, 163, 74);
            btnSacuvaj.FlatStyle = FlatStyle.Flat;
            btnSacuvaj.FlatAppearance.BorderSize = 0;
            btnSacuvaj.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSacuvaj.ForeColor = Color.White;
            btnSacuvaj.Location = new Point(235, 10);
            btnSacuvaj.Size = new Size(130, 36);
            btnSacuvaj.Text = "Sačuvaj";
            btnSacuvaj.Cursor = Cursors.Hand;
            btnSacuvaj.Click += btnSacuvaj_Click;

            // btnOtkazi
            btnOtkazi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOtkazi.BackColor = Color.FromArgb(107, 114, 128);
            btnOtkazi.FlatStyle = FlatStyle.Flat;
            btnOtkazi.FlatAppearance.BorderSize = 0;
            btnOtkazi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnOtkazi.ForeColor = Color.White;
            btnOtkazi.Location = new Point(125, 10);
            btnOtkazi.Size = new Size(100, 36);
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.Click += btnOtkazi_Click;

            // Form
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(400, 420);
            Controls.Add(pnlCard);
            Controls.Add(pnlButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Novi vlasnik";

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlCard;
        private Label lblNaslov;
        private Label lblImeL;
        private TextBox txtIme;
        private Label lblPrezimeL;
        private TextBox txtPrezime;
        private Label lblEmailL;
        private TextBox txtEmail;
        private CheckBox chkPromeniLozinku;
        private Label lblLozinkaL;
        private TextBox txtLozinka;
        private Label lblGreska;
        private Panel pnlButtons;
        private Button btnSacuvaj;
        private Button btnOtkazi;
    }
}
