using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelTop, panelLeft, pnlWelcome, pnlStats;
        private Label lblLogo, lblGreeting, lblWelcome, lblInstructions;
        private Label lblStatApartments, lblStatPersons, lblStatServices, lblStatDebt;
        private Button btnHome, btnApartments, btnPersons, btnPrivileges, btnServices;
        private Button btnCalculation, btnReports, btnSettings, btnHelp, btnExit;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tslStatus, tslDate;
        private Timer timerClock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timerClock = new Timer(components) { Interval = 1000 };
            timerClock.Tick += timerClock_Tick;

            panelTop = new Panel() { BackColor = Color.FromArgb(52, 73, 94), Dock = DockStyle.Top, Height = 55 };
            lblLogo = new Label() { Text = "🏠 ЖилКомУчет", Font = new Font("Arial", 18, FontStyle.Bold), ForeColor = Color.White, Location = new Point(20, 12), AutoSize = true };
            panelTop.Controls.Add(lblLogo);

            panelLeft = new Panel() { BackColor = Color.FromArgb(44, 62, 80), Dock = DockStyle.Left, Width = 220 };

            btnHome = MB("🏠  Главная"); btnHome.Click += btnHome_Click;
            btnApartments = MB("🏢  Квартиры"); btnApartments.Click += btnApartments_Click;
            btnPersons = MB("👥  Жильцы"); btnPersons.Click += btnPersons_Click;
            btnPrivileges = MB("🎫  Льготы"); btnPrivileges.Click += btnPrivileges_Click;
            btnServices = MB("🔧  Услуги и тарифы"); btnServices.Click += btnServices_Click;
            btnCalculation = MB("💰  Расчет квартплаты"); btnCalculation.Click += btnCalculation_Click;
            btnReports = MB("📊  Отчеты"); btnReports.Click += btnReports_Click;
            btnSettings = MB("⚙️  Настройки"); btnSettings.Click += btnSettings_Click;
            btnHelp = MB("❓  Справка"); btnHelp.Click += btnHelp_Click;

            btnExit = new Button() { Text = "🚪  Выход", Dock = DockStyle.Bottom, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.FromArgb(231, 76, 60), Font = new Font("Arial", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(15, 0, 0, 0), BackColor = Color.FromArgb(44, 62, 80), Cursor = Cursors.Hand };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += btnExit_Click;

            panelLeft.Controls.Add(btnExit);
            panelLeft.Controls.Add(btnHelp); panelLeft.Controls.Add(btnSettings);
            panelLeft.Controls.Add(Sep()); panelLeft.Controls.Add(btnReports);
            panelLeft.Controls.Add(btnCalculation); panelLeft.Controls.Add(Sep());
            panelLeft.Controls.Add(btnServices); panelLeft.Controls.Add(btnPrivileges);
            panelLeft.Controls.Add(btnPersons); panelLeft.Controls.Add(btnApartments);
            panelLeft.Controls.Add(Sep()); panelLeft.Controls.Add(btnHome);

            pnlWelcome = new Panel() { Dock = DockStyle.Top, BackColor = Color.FromArgb(236, 240, 241), Height = 160 };
            lblGreeting = new Label() { Font = new Font("Arial", 22, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 60 };
            lblWelcome = new Label() { Text = "Добро пожаловать в систему управления ЖКХ", Font = new Font("Arial", 13), ForeColor = Color.FromArgb(127, 140, 141), TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 35 };
            lblInstructions = new Label() { Text = "Выберите раздел в боковом меню слева", Font = new Font("Arial", 11), ForeColor = Color.FromArgb(52, 73, 94), TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top, Height = 30 };
            pnlWelcome.Controls.Add(lblInstructions); pnlWelcome.Controls.Add(lblWelcome); pnlWelcome.Controls.Add(lblGreeting);

            pnlStats = new Panel() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(236, 240, 241) };
            lblStatApartments = SC("🏢 Квартир: 0", Color.FromArgb(52, 152, 219), 40);
            lblStatPersons = SC("👥 Жильцов: 0", Color.FromArgb(46, 204, 113), 260);
            lblStatServices = SC("🔧 Услуг: 0", Color.FromArgb(155, 89, 182), 480);
            lblStatDebt = SC("💰 Долг: 0 руб.", Color.FromArgb(231, 76, 60), 700);
            pnlStats.Controls.Add(lblStatApartments); pnlStats.Controls.Add(lblStatPersons);
            pnlStats.Controls.Add(lblStatServices); pnlStats.Controls.Add(lblStatDebt);

            statusStrip1 = new StatusStrip() { BackColor = Color.FromArgb(236, 240, 241) };
            tslStatus = new ToolStripStatusLabel() { Text = "Готов к работе", Font = new Font("Arial", 9) };
            tslDate = new ToolStripStatusLabel() { Font = new Font("Arial", 9), TextAlign = ContentAlignment.MiddleRight, Spring = true };
            statusStrip1.Items.AddRange(new ToolStripItem[] { tslStatus, tslDate });

            Controls.Add(pnlStats); Controls.Add(pnlWelcome); Controls.Add(panelLeft);
            Controls.Add(panelTop); Controls.Add(statusStrip1);
            Text = "АИС \"ЖилКомУчет\""; StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized; BackColor = Color.White;
            Load += MainForm_Load;
        }

        private Button MB(string t)
        {
            Button b = new Button() { Text = t, Dock = DockStyle.Top, Height = 45, FlatStyle = FlatStyle.Flat, ForeColor = Color.White, Font = new Font("Arial", 11), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(15, 0, 0, 0), BackColor = Color.FromArgb(44, 62, 80), Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; b.Tag = t;
            return b;
        }

        private Label Sep() { return new Label() { Text = "──────────", ForeColor = Color.FromArgb(100, 100, 100), Dock = DockStyle.Top, Height = 18, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 7) }; }

        private Label SC(string t, Color c, int x)
        {
            return new Label() { Text = t, Font = new Font("Arial", 12, FontStyle.Bold), ForeColor = Color.White, BackColor = c, TextAlign = ContentAlignment.MiddleCenter, Size = new Size(200, 70), Location = new Point(x, 20) };
        }
    }
}