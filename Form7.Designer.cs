using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class ReportForm
    {
        private Label lblTitle;
        private Button btnMonthlyReport, btnDebtors, btnPrivileges, btnExport;
        private DataGridView dgvReport;

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.Text = "📊 Отчеты";
            this.Size = new Size(950, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Padding = new Padding(15);

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "Отчеты";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(15, 15);
            lblTitle.AutoSize = true;

            // Кнопки
            btnMonthlyReport = new Button();
            btnMonthlyReport.Text = "📊 Ведомость за месяц";
            btnMonthlyReport.Location = new Point(15, 55);
            btnMonthlyReport.Size = new Size(220, 40);
            btnMonthlyReport.BackColor = Color.FromArgb(52, 152, 219);
            btnMonthlyReport.ForeColor = Color.White;
            btnMonthlyReport.Font = new Font("Arial", 10, FontStyle.Bold);
            btnMonthlyReport.FlatStyle = FlatStyle.Flat;
            btnMonthlyReport.FlatAppearance.BorderSize = 0;
            btnMonthlyReport.Cursor = Cursors.Hand;
            btnMonthlyReport.Click += new System.EventHandler(this.btnMonthlyReport_Click);

            btnDebtors = new Button();
            btnDebtors.Text = "⚠️ Список должников";
            btnDebtors.Location = new Point(245, 55);
            btnDebtors.Size = new Size(220, 40);
            btnDebtors.BackColor = Color.FromArgb(231, 76, 60);
            btnDebtors.ForeColor = Color.White;
            btnDebtors.Font = new Font("Arial", 10, FontStyle.Bold);
            btnDebtors.FlatStyle = FlatStyle.Flat;
            btnDebtors.FlatAppearance.BorderSize = 0;
            btnDebtors.Cursor = Cursors.Hand;
            btnDebtors.Click += new System.EventHandler(this.btnDebtors_Click);

            btnPrivileges = new Button();
            btnPrivileges.Text = "🎫 Список льготников";
            btnPrivileges.Location = new Point(475, 55);
            btnPrivileges.Size = new Size(220, 40);
            btnPrivileges.BackColor = Color.FromArgb(46, 204, 113);
            btnPrivileges.ForeColor = Color.White;
            btnPrivileges.Font = new Font("Arial", 10, FontStyle.Bold);
            btnPrivileges.FlatStyle = FlatStyle.Flat;
            btnPrivileges.FlatAppearance.BorderSize = 0;
            btnPrivileges.Cursor = Cursors.Hand;
            btnPrivileges.Click += new System.EventHandler(this.btnPrivileges_Click);

            btnExport = new Button();
            btnExport.Text = "📥 Экспорт в Excel";
            btnExport.Location = new Point(705, 55);
            btnExport.Size = new Size(210, 40);
            btnExport.BackColor = Color.FromArgb(39, 174, 96);
            btnExport.ForeColor = Color.White;
            btnExport.Font = new Font("Arial", 10, FontStyle.Bold);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.Cursor = Cursors.Hand;
            btnExport.Click += new System.EventHandler(this.btnExport_Click);

            // Таблица
            dgvReport = new DataGridView();
            dgvReport.Location = new Point(15, 110);
            dgvReport.Size = new Size(905, 380);
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            // Добавляем на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(btnMonthlyReport);
            this.Controls.Add(btnDebtors);
            this.Controls.Add(btnPrivileges);
            this.Controls.Add(btnExport);
            this.Controls.Add(dgvReport);
        }
    }
}