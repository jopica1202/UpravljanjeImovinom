namespace UpravljanjeImovinom.Forms
{
    partial class FormPrijava
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblLogo = new Label();
            lblAppNaslov = new Label();
            pnlCard = new Panel();
            lblNaslov = new Label();
            lblEmailL = new Label();
            txtEmail = new TextBox();
            lblLozinkaL = new Label();
            txtLozinka = new TextBox();
            lblGreska = new Label();
            btnPrijava = new Button();
            pnlDivider = new Panel();
            btnRegistracija = new Button();

            pnlHeader.SuspendLayout();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlHeader.Controls.Add(lblAppNaslov);
            pnlHeader.Controls.Add(lblLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 130;

            // lblLogo
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI Emoji", 32F);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(175, 12);
            lblLogo.Text = "🏠";

            // lblAppNaslov
            lblAppNaslov.AutoSize = true;
            lblAppNaslov.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblAppNaslov.ForeColor = Color.White;
            lblAppNaslov.Location = new Point(95, 82);
            lblAppNaslov.Text = "Upravljanje Imovinom";

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(btnRegistracija);
            pnlCard.Controls.Add(pnlDivider);
            pnlCard.Controls.Add(btnPrijava);
            pnlCard.Controls.Add(lblGreska);
            pnlCard.Controls.Add(txtLozinka);
            pnlCard.Controls.Add(lblLozinkaL);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(lblEmailL);
            pnlCard.Controls.Add(lblNaslov);
            pnlCard.Location = new Point(40, 148);
            pnlCard.Size = new Size(355, 340);

            // lblNaslov
            lblNaslov.AutoSize = true;
            lblNaslov.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.FromArgb(17, 24, 39);
            lblNaslov.Location = new Point(16, 16);
            lblNaslov.Text = "Prijavite se";

            // lblEmailL
            lblEmailL.AutoSize = true;
            lblEmailL.Font = new Font("Segoe UI", 9.5F);
            lblEmailL.ForeColor = Color.FromArgb(17, 24, 39);
            lblEmailL.Location = new Point(16, 56);
            lblEmailL.Text = "Email adresa";

            // txtEmail
            txtEmail.BackColor = Color.FromArgb(249, 250, 251);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Location = new Point(16, 76);
            txtEmail.Size = new Size(320, 23);

            // lblLozinkaL
            lblLozinkaL.AutoSize = true;
            lblLozinkaL.Font = new Font("Segoe UI", 9.5F);
            lblLozinkaL.ForeColor = Color.FromArgb(17, 24, 39);
            lblLozinkaL.Location = new Point(16, 116);
            lblLozinkaL.Text = "Lozinka";

            // txtLozinka
            txtLozinka.BackColor = Color.FromArgb(249, 250, 251);
            txtLozinka.BorderStyle = BorderStyle.FixedSingle;
            txtLozinka.Font = new Font("Segoe UI", 9.5F);
            txtLozinka.Location = new Point(16, 136);
            txtLozinka.PasswordChar = '●';
            txtLozinka.Size = new Size(320, 23);

            // lblGreska
            lblGreska.AutoSize = true;
            lblGreska.Font = new Font("Segoe UI", 8.5F);
            lblGreska.ForeColor = Color.FromArgb(220, 38, 38);
            lblGreska.Location = new Point(16, 172);
            lblGreska.Text = "";

            // btnPrijava
            btnPrijava.BackColor = Color.FromArgb(37, 99, 235);
            btnPrijava.FlatStyle = FlatStyle.Flat;
            btnPrijava.FlatAppearance.BorderSize = 0;
            btnPrijava.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPrijava.ForeColor = Color.White;
            btnPrijava.Location = new Point(16, 192);
            btnPrijava.Size = new Size(320, 40);
            btnPrijava.Text = "Prijavi se";
            btnPrijava.Cursor = Cursors.Hand;
            btnPrijava.Click += btnPrijava_Click;

            // pnlDivider
            pnlDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlDivider.Location = new Point(16, 248);
            pnlDivider.Size = new Size(320, 1);

            // btnRegistracija
            btnRegistracija.BackColor = Color.FromArgb(239, 246, 255);
            btnRegistracija.FlatStyle = FlatStyle.Flat;
            btnRegistracija.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
            btnRegistracija.FlatAppearance.BorderSize = 1;
            btnRegistracija.Font = new Font("Segoe UI", 9.5F);
            btnRegistracija.ForeColor = Color.FromArgb(37, 99, 235);
            btnRegistracija.Location = new Point(16, 258);
            btnRegistracija.Size = new Size(320, 38);
            btnRegistracija.Text = "Nemate nalog? Registrujte se →";
            btnRegistracija.Cursor = Cursors.Hand;
            btnRegistracija.Click += btnRegistracija_Click;

            // FormPrijava
            AcceptButton = btnPrijava;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(435, 510);
            Controls.Add(pnlCard);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prijava – Upravljanje Imovinom";

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblLogo;
        private Label lblAppNaslov;
        private Panel pnlCard;
        private Label lblNaslov;
        private Label lblEmailL;
        private TextBox txtEmail;
        private Label lblLozinkaL;
        private TextBox txtLozinka;
        private Label lblGreska;
        private Button btnPrijava;
        private Panel pnlDivider;
        private Button btnRegistracija;
    }
}
