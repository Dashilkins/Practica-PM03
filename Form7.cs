using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        private void btnMonthlyReport_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "📊 Ведомость за месяц";
            string query = @"SELECT s.Name AS 'Услуга', COUNT(c.Id) AS 'Начислений',
                SUM(c.Amount) AS 'Начислено (руб.)', SUM(CASE WHEN c.IsPaid=1 THEN c.Amount ELSE 0 END) AS 'Оплачено (руб.)',
                SUM(CASE WHEN c.IsPaid=0 THEN c.Amount ELSE 0 END) AS 'Долг (руб.)'
                FROM Charges c JOIN Services s ON c.ServiceId=s.Id GROUP BY s.Name ORDER BY s.Name";
            ShowData(query);
        }

        private void btnDebtors_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "⚠️ Список должников";
            string query = @"SELECT a.Address AS 'Квартира', ISNULL(p.FullName,'-') AS 'Владелец',
                COUNT(c.Id) AS 'Не оплачено', SUM(c.Amount) AS 'Долг (руб.)'
                FROM Charges c JOIN Apartments a ON c.ApartmentId=a.Id LEFT JOIN Persons p ON a.OwnerId=p.Id
                WHERE c.IsPaid=0 GROUP BY a.Address, p.FullName HAVING SUM(c.Amount)>0 ORDER BY SUM(c.Amount) DESC";
            ShowData(query);
        }

        private void btnPrivileges_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "🎫 Список льготников";
            string query = @"SELECT p.FullName AS 'ФИО', pr.Name AS 'Льгота', pr.DiscountPercent AS 'Скидка %', 
                ISNULL(p.PhoneNumber,'-') AS 'Телефон'
                FROM Persons p JOIN Privileges pr ON p.PrivilegeId=pr.Id WHERE pr.DiscountPercent>0 ORDER BY pr.Name, p.FullName";
            ShowData(query);
        }

        private void ShowData(string query)
        {
            DataTable dt = DatabaseHelper.ExecuteQuery(query);
            dgvReport.DataSource = dt;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.RowHeadersVisible = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvReport.RowTemplate.Height = 28;
            dgvReport.EnableHeadersVisualStyles = false;
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportHelper.ExportToExcel(dgvReport, "Отчет");
        }
    }
}