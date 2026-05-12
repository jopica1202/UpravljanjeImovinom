namespace UpravljanjeImovinom.Forms
{
    partial class FormDodajImovinu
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
            lblAdresaL = new Label();
            txtAdresa = new TextBox();
            lblPovrsinaL = new Label();
            txtPovrsina = new TextBox();
            lblCenaL = new Label();
            cboCena = new ComboBox();
            pnlPreviewBox = new Panel();
            lblPreview = new Label();
            lblGreska = new Label();
            pnlButtons = new Panel();
            btnSacuvaj = new Button();
            btnOtkazi = new Button();

            pnlCard.SuspendLayout();
            pnlPreviewBox.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();

            // pnlCard
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblGreska);
            pnlCard.Controls.Add(pnlPreviewBox);
            pnlCard.Controls.Add(cboCena);
            pnlCard.Controls.Add(lblCenaL);
            pnlCard.Controls.Add(txtPovrsina);
            pnlCard.Controls.Add(lblPovrsinaL);
            pnlCard.Controls.Add(txtAdresa);
            pnlCard.Controls.Add(lblAdresaL);
            pnlCard.Controls.Add(lblNaslov);
            pnlCard.Location = new Point(20, 20);
            pnlCard.Size = new Size(435, 380);

            // lblNaslov
            lblNaslov.AutoSize = true;
            lblNaslov.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNaslov.ForeColor = Color.FromArgb(17, 24, 39);
            lblNaslov.Location = new Point(12, 12);
            lblNaslov.Text = "➕  Nova imovina";

            // lblAdresaL
            lblAdresaL.AutoSize = true;
            lblAdresaL.Font = new Font("Segoe UI", 9.5F);
            lblAdresaL.Location = new Point(12, 50);
            lblAdresaL.Text = "Adresa";

            // txtAdresa
            txtAdresa.BackColor = Color.FromArgb(249, 250, 251);
            txtAdresa.BorderStyle = BorderStyle.FixedSingle;
            txtAdresa.Font = new Font("Segoe UI", 9.5F);
            txtAdresa.Location = new Point(12, 70);
            txtAdresa.Size = new Size(409, 23);

            // lblPovrsinaL
            lblPovrsinaL.AutoSize = true;
            lblPovrsinaL.Font = new Font("Segoe UI", 9.5F);
            lblPovrsinaL.Location = new Point(12, 106);
            lblPovrsinaL.Text = "Površina (m²)";

            // txtPovrsina
            txtPovrsina.BackColor = Color.FromArgb(249, 250, 251);
            txtPovrsina.BorderStyle = BorderStyle.FixedSingle;
            txtPovrsina.Font = new Font("Segoe UI", 9.5F);
            txtPovrsina.Location = new Point(12, 126);
            txtPovrsina.Size = new Size(200, 23);
            txtPovrsina.TextChanged += txtPovrsina_TextChanged;

            // lblCenaL
            lblCenaL.AutoSize = true;
            lblCenaL.Font = new Font("Segoe UI", 9.5F);
            lblCenaL.Location = new Point(12, 162);
            lblCenaL.Text = "Tip imovine i zona";

            // cboCena
            cboCena.BackColor = Color.FromArgb(249, 250, 251);
            cboCena.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCena.Font = new Font("Segoe UI", 9.5F);
            cboCena.Location = new Point(12, 182);
            cboCena.Size = new Size(409, 24);
            cboCena.SelectedIndexChanged += cboCena_SelectedIndexChanged;

            // pnlPreviewBox
            pnlPreviewBox.BackColor = Color.FromArgb(239, 246, 255);
            pnlPreviewBox.BorderStyle = BorderStyle.FixedSingle;
            pnlPreviewBox.Controls.Add(lblPreview);
            pnlPreviewBox.Location = new Point(12, 220);
            pnlPreviewBox.Size = new Size(409, 60);

            // lblPreview
            lblPreview.Font = new Font("Segoe UI", 9.5F);
            lblPreview.ForeColor = Color.FromArgb(107, 114, 128);
            lblPreview.Location = new Point(8, 8);
            lblPreview.Size = new Size(390, 44);
            lblPreview.Text = "Izaberite tip i unesite površinu za preračun...";

            // lblGreska
            lblGreska.AutoSize = true;
            lblGreska.Font = new Font("Segoe UI", 8.5F);
            lblGreska.ForeColor = Color.FromArgb(220, 38, 38);
            lblGreska.Location = new Point(12, 292);
            lblGreska.Text = "";

            // pnlButtons
            pnlButtons.BackColor = Color.FromArgb(245, 247, 250);
            pnlButtons.Controls.Add(btnOtkazi);
            pnlButtons.Controls.Add(btnSacuvaj);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Height = 56;

            // btnSacuvaj
            btnSacuvaj.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSacuvaj.BackColor = Color.FromArgb(22, 163, 74);
            btnSacuvaj.FlatStyle = FlatStyle.Flat;
            btnSacuvaj.FlatAppearance.BorderSize = 0;
            btnSacuvaj.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSacuvaj.ForeColor = Color.White;
            btnSacuvaj.Location = new Point(295, 10);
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
            btnOtkazi.Location = new Point(185, 10);
            btnOtkazi.Size = new Size(100, 36);
            btnOtkazi.Text = "Otkaži";
            btnOtkazi.Cursor = Cursors.Hand;
            btnOtkazi.Click += btnOtkazi_Click;

            // Form
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(475, 480);
            Controls.Add(pnlCard);
            Controls.Add(pnlButtons);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dodaj imovinu";

            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlPreviewBox.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlCard;
        private Label lblNaslov;
        private Label lblAdresaL;
        private TextBox txtAdresa;
        private Label lblPovrsinaL;
        private TextBox txtPovrsina;
        private Label lblCenaL;
        private ComboBox cboCena;
        private Panel pnlPreviewBox;
        private Label lblPreview;
        private Label lblGreska;
        private Panel pnlButtons;
        private Button btnSacuvaj;
        private Button btnOtkazi;
    }
}
