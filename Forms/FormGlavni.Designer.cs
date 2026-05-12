namespace UpravljanjeImovinom.Forms
{
    partial class FormGlavni
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            pnlLogo = new Panel();
            lblLogoTekst = new Label();
            pnlUserInfo = new Panel();
            lblKorisnik = new Label();
            lblEmail = new Label();
            pnlNav = new Panel();
            btnNavImovina = new Button();
            btnNavVlasnici = new Button();
            btnNavPorezi = new Button();
            btnOdjava = new Button();

            tabControl = new TabControl();

            // Tab 1 - Imovina
            tabImovina = new TabPage();
            pnlImovinaHeader = new Panel();
            lblImovinaNaslov = new Label();
            lblImovinaPod = new Label();
            pnlImovinaToolbar = new Panel();
            btnDodajImovinu = new Button();
            btnIzmeniImovinu = new Button();
            btnObrisiImovinu = new Button();
            btnOsveziImovinu = new Button();
            gridImovina = new DataGridView();

            // Tab 2 - Vlasnici
            tabVlasnici = new TabPage();
            pnlVlasniciHeader = new Panel();
            lblVlasniciNaslov = new Label();
            lblVlasniciPod = new Label();
            pnlVlasniciToolbar = new Panel();
            btnDodajVlasnika = new Button();
            btnIzmeniVlasnika = new Button();
            btnObrisiVlasnika = new Button();
            gridVlasnici = new DataGridView();

            // Tab 3 - Porezi
            tabPorezi = new TabPage();
            pnlPoreziHeader = new Panel();
            lblPoreziNaslov = new Label();
            lblPoreziPod = new Label();
            pnlSummary = new Panel();
            pnlCardVrednost = new Panel();
            lblCardVrednostTitle = new Label();
            lblUkupnoVrednost = new Label();
            pnlCardPorez = new Panel();
            lblCardPorezTitle = new Label();
            lblUkupnoPorez = new Label();
            gridPorezi = new DataGridView();

            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlUserInfo.SuspendLayout();
            pnlNav.SuspendLayout();
            tabControl.SuspendLayout();
            tabImovina.SuspendLayout();
            tabVlasnici.SuspendLayout();
            tabPorezi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridImovina).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridVlasnici).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridPorezi).BeginInit();
            SuspendLayout();

            // ── SIDEBAR ──────────────────────────────────────────
            pnlSidebar.BackColor = Color.FromArgb(30, 41, 59);
            pnlSidebar.Controls.Add(pnlNav);
            pnlSidebar.Controls.Add(btnOdjava);
            pnlSidebar.Controls.Add(pnlUserInfo);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Width = 220;

            // pnlLogo
            pnlLogo.BackColor = Color.FromArgb(37, 99, 235);
            pnlLogo.Controls.Add(lblLogoTekst);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Height = 65;

            lblLogoTekst.Dock = DockStyle.Fill;
            lblLogoTekst.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLogoTekst.ForeColor = Color.White;
            lblLogoTekst.Text = "🏠 Imovina";
            lblLogoTekst.TextAlign = ContentAlignment.MiddleCenter;

            // pnlUserInfo
            pnlUserInfo.BackColor = Color.FromArgb(15, 23, 42);
            pnlUserInfo.Controls.Add(lblEmail);
            pnlUserInfo.Controls.Add(lblKorisnik);
            pnlUserInfo.Dock = DockStyle.Top;
            pnlUserInfo.Height = 70;

            lblKorisnik.AutoSize = true;
            lblKorisnik.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKorisnik.ForeColor = Color.White;
            lblKorisnik.Location = new Point(14, 12);
            lblKorisnik.Text = "";

            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 8F);
            lblEmail.ForeColor = Color.FromArgb(148, 163, 184);
            lblEmail.Location = new Point(14, 36);
            lblEmail.Text = "";

            // pnlNav
            pnlNav.BackColor = Color.FromArgb(30, 41, 59);
            pnlNav.Controls.Add(btnNavPorezi);
            pnlNav.Controls.Add(btnNavVlasnici);
            pnlNav.Controls.Add(btnNavImovina);
            pnlNav.Dock = DockStyle.Fill;
            pnlNav.Padding = new Padding(12, 16, 12, 16);

            ConfigNavBtn(btnNavImovina, "🏠  Moja Imovina", new Point(12, 16));
            ConfigNavBtn(btnNavVlasnici, "👥  Vlasnici", new Point(12, 68));
            ConfigNavBtn(btnNavPorezi, "📊  Porezi & Cene", new Point(12, 120));
            btnNavImovina.Click += NavBtn_Click;
            btnNavVlasnici.Click += NavBtn_Click;
            btnNavPorezi.Click += NavBtn_Click;

            // btnOdjava
            btnOdjava.BackColor = Color.Transparent;
            btnOdjava.Dock = DockStyle.Bottom;
            btnOdjava.FlatStyle = FlatStyle.Flat;
            btnOdjava.FlatAppearance.BorderSize = 0;
            btnOdjava.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnOdjava.Font = new Font("Segoe UI", 9F);
            btnOdjava.ForeColor = Color.FromArgb(248, 113, 113);
            btnOdjava.Height = 44;
            btnOdjava.Padding = new Padding(12, 0, 0, 0);
            btnOdjava.Text = "⬅  Odjava";
            btnOdjava.TextAlign = ContentAlignment.MiddleLeft;
            btnOdjava.Cursor = Cursors.Hand;
            btnOdjava.Click += btnOdjava_Click;

            // ── TAB CONTROL ──────────────────────────────────────
            tabControl.Appearance = TabAppearance.FlatButtons;
            tabControl.Controls.Add(tabImovina);
            tabControl.Controls.Add(tabVlasnici);
            tabControl.Controls.Add(tabPorezi);
            tabControl.Dock = DockStyle.Fill;
            tabControl.ItemSize = new Size(0, 1);
            tabControl.SizeMode = TabSizeMode.Fixed;

            // ── TAB 1: IMOVINA ───────────────────────────────────
            tabImovina.BackColor = Color.FromArgb(245, 247, 250);
            tabImovina.Controls.Add(gridImovina);
            tabImovina.Controls.Add(pnlImovinaToolbar);
            tabImovina.Controls.Add(pnlImovinaHeader);
            tabImovina.Padding = new Padding(0);

            ConfigHeader(pnlImovinaHeader, lblImovinaNaslov, "Moja Imovina", lblImovinaPod, "Nekretnine u vašem vlasništvu");

            pnlImovinaToolbar.BackColor = Color.FromArgb(245, 247, 250);
            pnlImovinaToolbar.Controls.Add(btnOsveziImovinu);
            pnlImovinaToolbar.Controls.Add(btnObrisiImovinu);
            pnlImovinaToolbar.Controls.Add(btnIzmeniImovinu);
            pnlImovinaToolbar.Controls.Add(btnDodajImovinu);
            pnlImovinaToolbar.Dock = DockStyle.Top;
            pnlImovinaToolbar.Height = 52;
            pnlImovinaToolbar.Padding = new Padding(24, 8, 24, 8);

            ConfigToolBtn(btnDodajImovinu, "➕  Dodaj", Color.FromArgb(22, 163, 74), new Point(24, 8));
            ConfigToolBtn(btnIzmeniImovinu, "✏️  Izmeni", Color.FromArgb(37, 99, 235), new Point(162, 8));
            ConfigToolBtn(btnObrisiImovinu, "🗑  Obriši", Color.FromArgb(220, 38, 38), new Point(300, 8));
            ConfigToolBtn(btnOsveziImovinu, "🔄  Osveži", Color.FromArgb(107, 114, 128), new Point(438, 8), 110);
            btnDodajImovinu.Click += btnDodajImovinu_Click;
            btnIzmeniImovinu.Click += btnIzmeniImovinu_Click;
            btnObrisiImovinu.Click += btnObrisiImovinu_Click;
            btnOsveziImovinu.Click += btnOsveziImovinu_Click;

            ConfigGrid(gridImovina);
            gridImovina.Dock = DockStyle.Fill;

            // ── TAB 2: VLASNICI ──────────────────────────────────
            tabVlasnici.BackColor = Color.FromArgb(245, 247, 250);
            tabVlasnici.Controls.Add(gridVlasnici);
            tabVlasnici.Controls.Add(pnlVlasniciToolbar);
            tabVlasnici.Controls.Add(pnlVlasniciHeader);

            ConfigHeader(pnlVlasniciHeader, lblVlasniciNaslov, "Vlasnici", lblVlasniciPod, "Upravljanje nalozima vlasnika");

            pnlVlasniciToolbar.BackColor = Color.FromArgb(245, 247, 250);
            pnlVlasniciToolbar.Controls.Add(btnObrisiVlasnika);
            pnlVlasniciToolbar.Controls.Add(btnIzmeniVlasnika);
            pnlVlasniciToolbar.Controls.Add(btnDodajVlasnika);
            pnlVlasniciToolbar.Dock = DockStyle.Top;
            pnlVlasniciToolbar.Height = 52;

            ConfigToolBtn(btnDodajVlasnika, "➕  Dodaj", Color.FromArgb(22, 163, 74), new Point(24, 8));
            ConfigToolBtn(btnIzmeniVlasnika, "✏️  Izmeni", Color.FromArgb(37, 99, 235), new Point(162, 8));
            ConfigToolBtn(btnObrisiVlasnika, "🗑  Obriši", Color.FromArgb(220, 38, 38), new Point(300, 8));
            btnDodajVlasnika.Click += btnDodajVlasnika_Click;
            btnIzmeniVlasnika.Click += btnIzmeniVlasnika_Click;
            btnObrisiVlasnika.Click += btnObrisiVlasnika_Click;

            ConfigGrid(gridVlasnici);
            gridVlasnici.Dock = DockStyle.Fill;

            // ── TAB 3: POREZI ────────────────────────────────────
            tabPorezi.BackColor = Color.FromArgb(245, 247, 250);
            tabPorezi.Controls.Add(gridPorezi);
            tabPorezi.Controls.Add(pnlSummary);
            tabPorezi.Controls.Add(pnlPoreziHeader);

            ConfigHeader(pnlPoreziHeader, lblPoreziNaslov, "Porezi & Cene", lblPoreziPod, "Prikaz poreskih obaveza za vašu imovinu");

            pnlSummary.BackColor = Color.FromArgb(245, 247, 250);
            pnlSummary.Controls.Add(pnlCardPorez);
            pnlSummary.Controls.Add(pnlCardVrednost);
            pnlSummary.Dock = DockStyle.Top;
            pnlSummary.Height = 88;
            pnlSummary.Padding = new Padding(24, 8, 24, 8);

            ConfigSummaryCard(pnlCardVrednost, lblCardVrednostTitle, "Ukupna vrednost", lblUkupnoVrednost, Color.FromArgb(37, 99, 235), new Point(24, 8));
            ConfigSummaryCard(pnlCardPorez, lblCardPorezTitle, "Godišnji porez", lblUkupnoPorez, Color.FromArgb(234, 88, 12), new Point(262, 8));

            ConfigGrid(gridPorezi);
            gridPorezi.Dock = DockStyle.Fill;

            // ── FORM ─────────────────────────────────────────────
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1050, 680);
            Controls.Add(tabControl);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(900, 580);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Upravljanje Imovinom";

            pnlSidebar.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlUserInfo.ResumeLayout(false);
            pnlUserInfo.PerformLayout();
            pnlNav.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tabImovina.ResumeLayout(false);
            tabVlasnici.ResumeLayout(false);
            tabPorezi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridImovina).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridVlasnici).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridPorezi).EndInit();
            ResumeLayout(false);

            // Set initial nav state
            SelectTab(0);
        }

        private static void ConfigNavBtn(Button btn, string text, Point loc)
        {
            btn.BackColor = Color.Transparent;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btn.Font = new Font("Segoe UI", 10F);
            btn.ForeColor = Color.FromArgb(148, 163, 184);
            btn.Location = loc;
            btn.Size = new Size(196, 44);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(10, 0, 0, 0);
        }

        private static void ConfigToolBtn(Button btn, string text, Color color, Point loc, int width = 130)
        {
            btn.BackColor = color;
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.Location = loc;
            btn.Size = new Size(width, 36);
            btn.Text = text;
        }

        private static void ConfigHeader(Panel pnl, Label lblTitle, string title, Label lblSub, string sub)
        {
            pnl.BackColor = Color.FromArgb(245, 247, 250);
            pnl.Controls.Add(lblSub);
            pnl.Controls.Add(lblTitle);
            pnl.Dock = DockStyle.Top;
            pnl.Height = 62;
            pnl.Padding = new Padding(24, 0, 24, 0);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(24, 8);
            lblTitle.Text = title;

            lblSub.AutoSize = true;
            lblSub.Font = new Font("Segoe UI", 9.5F);
            lblSub.ForeColor = Color.FromArgb(107, 114, 128);
            lblSub.Location = new Point(24, 36);
            lblSub.Text = sub;
        }

        private static void ConfigGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(107, 114, 128);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 6, 4, 6);
            grid.ColumnHeadersHeight = 36;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(229, 231, 235);
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 34;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private static void ConfigSummaryCard(Panel pnl, Label lblTitle, string title, Label lblVal, Color accent, Point loc)
        {
            pnl.BackColor = Color.White;
            pnl.BorderStyle = BorderStyle.FixedSingle;
            pnl.Controls.Add(lblVal);
            pnl.Controls.Add(lblTitle);
            pnl.Location = loc;
            pnl.Size = new Size(220, 64);

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 8.5F);
            lblTitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblTitle.Location = new Point(14, 10);
            lblTitle.Text = title;

            lblVal.AutoSize = true;
            lblVal.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblVal.ForeColor = accent;
            lblVal.Location = new Point(14, 30);
            lblVal.Text = "0 RSD";
        }

        // Controls
        private Panel pnlSidebar;
        private Panel pnlLogo;
        private Label lblLogoTekst;
        private Panel pnlUserInfo;
        private Label lblKorisnik;
        private Label lblEmail;
        private Panel pnlNav;
        private Button btnNavImovina;
        private Button btnNavVlasnici;
        private Button btnNavPorezi;
        private Button btnOdjava;
        private TabControl tabControl;
        private TabPage tabImovina;
        private Panel pnlImovinaHeader;
        private Label lblImovinaNaslov;
        private Label lblImovinaPod;
        private Panel pnlImovinaToolbar;
        private Button btnDodajImovinu;
        private Button btnIzmeniImovinu;
        private Button btnObrisiImovinu;
        private Button btnOsveziImovinu;
        private DataGridView gridImovina;
        private TabPage tabVlasnici;
        private Panel pnlVlasniciHeader;
        private Label lblVlasniciNaslov;
        private Label lblVlasniciPod;
        private Panel pnlVlasniciToolbar;
        private Button btnDodajVlasnika;
        private Button btnIzmeniVlasnika;
        private Button btnObrisiVlasnika;
        private DataGridView gridVlasnici;
        private TabPage tabPorezi;
        private Panel pnlPoreziHeader;
        private Label lblPoreziNaslov;
        private Label lblPoreziPod;
        private Panel pnlSummary;
        private Panel pnlCardVrednost;
        private Label lblCardVrednostTitle;
        private Label lblUkupnoVrednost;
        private Panel pnlCardPorez;
        private Label lblCardPorezTitle;
        private Label lblUkupnoPorez;
        private DataGridView gridPorezi;
    }
}
