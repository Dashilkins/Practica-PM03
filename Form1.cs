using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class MainForm : Form
    {
        private Button activeButton = null;
        private string lastName, firstName, middleName, role, username;
        private Panel currentFormPanel = null;

        public MainForm(string lastName, string firstName, string middleName, string role, string username)
        {
            InitializeComponent();
            this.lastName = lastName;
            this.firstName = firstName;
            this.middleName = middleName;
            this.role = role;
            this.username = username;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            UpdateStatusBar();
            ShowWelcome();
            LoadStatistics();
            timerClock.Start();
            DatabaseHelper.LogChange(username, "Вход в систему", "System");
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            tslDate.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
        }

        private void UpdateStatusBar()
        {
            string display = string.IsNullOrEmpty(middleName) ? $"{lastName} {firstName}" : $"{lastName} {firstName} {middleName}";
            tslStatus.Text = $"👤 {display} ({role})";
            tslDate.Text = DateTime.Now.ToString("dd.MM.yyyy  HH:mm:ss");
        }

        private void LoadStatistics()
        {
            try
            {
                DataTable stats = DatabaseHelper.ExecuteQuery(@"SELECT (SELECT COUNT(*) FROM Apartments) AS A, (SELECT COUNT(*) FROM Persons) AS P, (SELECT COUNT(*) FROM Services) AS S, ISNULL((SELECT SUM(Amount) FROM Charges WHERE IsPaid=0),0) AS D");
                if (stats.Rows.Count > 0)
                {
                    lblStatApartments.Text = $"Квартир: {stats.Rows[0]["A"]}";
                    lblStatPersons.Text = $"Жильцов: {stats.Rows[0]["P"]}";
                    lblStatServices.Text = $"Услуг: {stats.Rows[0]["S"]}";
                    lblStatDebt.Text = $"Долг: {Convert.ToDecimal(stats.Rows[0]["D"]):N2} руб.";
                }
            }
            catch { }
        }

        private void ShowWelcome()
        {
            foreach (Control c in this.Controls)
                if (c is Panel && c != panelTop && c != panelLeft && c != statusStrip1) c.Visible = false;

            pnlWelcome.Visible = true;
            pnlStats.Visible = true;

            string greeting = GetGreeting();
            string display = string.IsNullOrEmpty(middleName) ? $"{firstName} {lastName}" : $"{firstName} {middleName} {lastName}";
            lblGreeting.Text = $"{greeting}, {display}!";
        }

        private void HideWelcome() { pnlWelcome.Visible = false; pnlStats.Visible = false; }

        private string GetGreeting()
        {
            int h = DateTime.Now.Hour;
            if (h >= 5 && h < 12) return "Доброе утро";
            if (h >= 12 && h < 17) return "Добрый день";
            if (h >= 17 && h < 23) return "Добрый вечер";
            return "Доброй ночи";
        }

        private void SetActiveButton(Button btn)
        {
            if (activeButton != null) { activeButton.BackColor = Color.FromArgb(44, 62, 80); activeButton.ForeColor = Color.White; }
            btn.BackColor = Color.FromArgb(52, 152, 219);
            activeButton = btn;
        }

        private void OpenForm(Form form, Button btn)
        {
            HideWelcome();
            SetActiveButton(btn);
            if (currentFormPanel != null) { this.Controls.Remove(currentFormPanel); currentFormPanel.Dispose(); }

            Panel fp = new Panel() { Dock = DockStyle.Fill, BackColor = Color.FromArgb(236, 240, 241) };
            form.TopLevel = false; form.FormBorderStyle = FormBorderStyle.None; form.Dock = DockStyle.Fill;
            fp.Controls.Add(form); this.Controls.Add(fp); fp.BringToFront(); form.Show();
            currentFormPanel = fp;
            tslStatus.Text = $"📋 {btn.Tag?.ToString() ?? btn.Text}";
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (activeButton != null) { activeButton.BackColor = Color.FromArgb(44, 62, 80); activeButton.ForeColor = Color.White; activeButton = null; }
            if (currentFormPanel != null) { this.Controls.Remove(currentFormPanel); currentFormPanel.Dispose(); currentFormPanel = null; }
            ShowWelcome(); LoadStatistics(); UpdateStatusBar();
        }

        private void btnApartments_Click(object sender, EventArgs e) => OpenForm(new ApartmentsForm(username), btnApartments);
        private void btnPersons_Click(object sender, EventArgs e) => OpenForm(new PersonsForm(username), btnPersons);
        private void btnPrivileges_Click(object sender, EventArgs e) => OpenForm(new PrivilegesForm(username), btnPrivileges);
        private void btnServices_Click(object sender, EventArgs e) => OpenForm(new ServicesForm(username), btnServices);
        private void btnCalculation_Click(object sender, EventArgs e) => OpenForm(new CalculationForm(username), btnCalculation);
        private void btnReports_Click(object sender, EventArgs e) => OpenForm(new ReportForm(), btnReports);

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm sf = new SettingsForm(username);
            sf.ShowDialog();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            new HelpForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DatabaseHelper.LogChange(username, "Выход из системы", "System");
                Application.Exit();
            }
        }
    }
}