using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class CalculationForm : Form
    {
        private DataTable fullData;
        private bool isHistoryMode = false;

        public CalculationForm(string username = "")
        {
            InitializeComponent();
        }

        private void CalculationForm_Load(object sender, EventArgs e)
        {
            dtpPeriod.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            LoadCurrentData();
        }

        private void LoadCurrentData()
        {
            string period = dtpPeriod.Value.ToString("yyyy-MM-01");
            string query = $@"SELECT c.Id, a.Address AS 'Квартира', s.Name AS 'Услуга', 
                s.CurrentTariff AS 'Тариф', c.DiscountApplied AS 'Льгота %',
                c.Amount AS 'Сумма', 
                CASE WHEN ISNULL(c.IsPaid,0)=1 THEN N'Да' ELSE N'Нет' END AS 'Оплачено',
                ISNULL(CONVERT(NVARCHAR, c.PaymentDate, 104), '-') AS 'Дата оплаты',
                c.IsPaid, c.Period AS 'Период'
                FROM Charges c JOIN Apartments a ON c.ApartmentId=a.Id JOIN Services s ON c.ServiceId=s.Id
                WHERE c.Period='{period}' ORDER BY a.Address, s.Name";
            fullData = DatabaseHelper.ExecuteQuery(query);
            dgvCharges.DataSource = fullData;
            dgvCharges.Columns["Id"].Visible = false;
            dgvCharges.Columns["IsPaid"].Visible = false;
            FormatGrid();
            if (fullData.Rows.Count > 0)
                lblTotal.Text = $"ИТОГО за {dtpPeriod.Value:MMMM yyyy}: {fullData.AsEnumerable().Sum(r => Convert.ToDecimal(r["Сумма"])):N2} руб.";
            else
                lblTotal.Text = "Нет данных за выбранный период";

            isHistoryMode = false;
        }

        private void LoadHistory()
        {
            string query = @"SELECT c.Id, a.Address AS 'Квартира', s.Name AS 'Услуга', 
                s.CurrentTariff AS 'Тариф', c.DiscountApplied AS 'Льгота %',
                c.Amount AS 'Сумма', 
                CASE WHEN ISNULL(c.IsPaid,0)=1 THEN N'Да' ELSE N'Нет' END AS 'Оплачено',
                ISNULL(CONVERT(NVARCHAR, c.PaymentDate, 104), '-') AS 'Дата оплаты',
                c.IsPaid, c.Period AS 'Период'
                FROM Charges c JOIN Apartments a ON c.ApartmentId=a.Id JOIN Services s ON c.ServiceId=s.Id
                ORDER BY c.Period DESC, a.Address, s.Name";
            fullData = DatabaseHelper.ExecuteQuery(query);
            dgvCharges.DataSource = fullData;
            dgvCharges.Columns["Id"].Visible = false;
            dgvCharges.Columns["IsPaid"].Visible = false;
            FormatGrid();
            lblTotal.Text = $"ИСТОРИЯ ВСЕХ НАЧИСЛЕНИЙ (всего записей: {fullData.Rows.Count})";
            isHistoryMode = true;
        }

        private void FormatGrid()
        {
            dgvCharges.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCharges.BackgroundColor = Color.White;
            dgvCharges.ReadOnly = true;
            dgvCharges.AllowUserToAddRows = false;
            dgvCharges.RowHeadersVisible = false;
            dgvCharges.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCharges.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgvCharges.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCharges.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgvCharges.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvCharges.RowTemplate.Height = 28;
            dgvCharges.EnableHeadersVisualStyles = false;

            // Раскрашиваем оплаченные строки
            dgvCharges.CellFormatting += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgvCharges.Rows[e.RowIndex].Cells["Оплачено"].Value?.ToString() == "Да")
                {
                    dgvCharges.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200);
                    dgvCharges.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(0, 100, 0);
                }
            };
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string period = dtpPeriod.Value.ToString("yyyy-MM-01");

            DialogResult result = MessageBox.Show(
                $"Пересчитать начисления за {dtpPeriod.Value:MMMM yyyy}?\n\nОплаченные записи останутся без изменений.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            Cursor = Cursors.WaitCursor;
            btnCalculate.Enabled = false;
            try
            {
                // Удаляем только неоплаченные начисления за этот период
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Charges WHERE Period='{period}' AND IsPaid=0");

                DataTable apartments = DatabaseHelper.ExecuteQuery(@"
                    SELECT a.Id, a.HeatedArea, a.ResidentsCount, 
                    ISNULL(pr.DiscountPercent, 0) AS Discount
                    FROM Apartments a
                    LEFT JOIN Persons p ON a.OwnerId = p.Id
                    LEFT JOIN Privileges pr ON p.PrivilegeId = pr.Id");

                DataTable services = DatabaseHelper.ExecuteQuery("SELECT * FROM Services");

                int count = 0;
                foreach (DataRow apt in apartments.Rows)
                {
                    int aptId = Convert.ToInt32(apt["Id"]);
                    float area = Convert.ToSingle(apt["HeatedArea"]);
                    int residents = Convert.ToInt32(apt["ResidentsCount"]);
                    float discount = Convert.ToSingle(apt["Discount"]);

                    foreach (DataRow srv in services.Rows)
                    {
                        int srvId = Convert.ToInt32(srv["Id"]);
                        float tariff = Convert.ToSingle(srv["CurrentTariff"]);
                        string calcType = srv["CalculationType"].ToString();

                        // Проверяем, есть ли уже оплаченная запись
                        object paid = DatabaseHelper.ExecuteScalar(
                            $"SELECT COUNT(*) FROM Charges WHERE ApartmentId={aptId} AND ServiceId={srvId} AND Period='{period}' AND IsPaid=1");
                        if (Convert.ToInt32(paid) > 0) continue;

                        float baseAmount = calcType == "per_area" ? area * tariff :
                                          calcType == "per_person" ? residents * tariff : tariff;
                        float final = (float)Math.Round(baseAmount * (1 - discount / 100f), 2);

                        int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Charges"));
                        DatabaseHelper.ExecuteNonQuery($"INSERT INTO Charges (Id, ApartmentId, ServiceId, Period, Amount, DiscountApplied) VALUES ({newId}, {aptId}, {srvId}, '{period}', {final.ToString(System.Globalization.CultureInfo.InvariantCulture)}, {discount})");
                        count++;
                    }
                }
                LoadCurrentData();
                MessageBox.Show($"Добавлено {count} начислений за {dtpPeriod.Value:MMMM yyyy}!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
            finally { Cursor = Cursors.Default; btnCalculate.Enabled = true; }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (dgvCharges.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку для оплаты!", "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (isHistoryMode)
            {
                MessageBox.Show("В режиме истории оплата недоступна. Вернитесь к текущему периоду.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string apartment = dgvCharges.CurrentRow.Cells["Квартира"].Value.ToString();
            string service = dgvCharges.CurrentRow.Cells["Услуга"].Value.ToString();
            string paid = dgvCharges.CurrentRow.Cells["Оплачено"].Value.ToString();

            if (paid == "Да")
            {
                MessageBox.Show("Эта услуга уже оплачена!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Выберите вариант оплаты:\n\nКвартира: {apartment}\nУслуга: {service}\n\n«Да» — оплатить ТОЛЬКО эту услугу\n«Нет» — оплатить ВСЕ услуги в этой квартире\n«Отмена» — ничего не оплачивать",
                "Оплата", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (result == DialogResult.Cancel) return;

            string period = dtpPeriod.Value.ToString("yyyy-MM-01");

            if (result == DialogResult.Yes)
            {
                // Оплатить только выбранную услугу
                int id = Convert.ToInt32(dgvCharges.CurrentRow.Cells["Id"].Value);
                DatabaseHelper.ExecuteNonQuery($"UPDATE Charges SET IsPaid=1, PaymentDate=GETDATE() WHERE Id={id}");
                MessageBox.Show($"Оплачено: {service} - {apartment}", "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Оплатить все услуги в квартире
                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    $"SELECT COUNT(*) FROM Charges WHERE ApartmentId=(SELECT Id FROM Apartments WHERE Address=N'{apartment.Replace("'", "''")}') AND Period='{period}' AND IsPaid=0"));

                if (count == 0)
                {
                    MessageBox.Show("Все услуги в этой квартире уже оплачены!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DatabaseHelper.ExecuteNonQuery($@"
                    UPDATE Charges SET IsPaid=1, PaymentDate=GETDATE()
                    WHERE ApartmentId=(SELECT Id FROM Apartments WHERE Address=N'{apartment.Replace("'", "''")}')
                    AND Period='{period}' AND IsPaid=0");

                MessageBox.Show($"Оплачено {count} услуг(а) в квартире: {apartment}", "Оплата", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadCurrentData();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (isHistoryMode)
            {
                LoadCurrentData();
                btnHistory.Text = "📜 История";
            }
            else
            {
                LoadHistory();
                btnHistory.Text = "📋 Текущий период";
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvCharges.CurrentRow == null) { MessageBox.Show("Выберите строку!"); return; }
            string apt = dgvCharges.CurrentRow.Cells["Квартира"].Value.ToString();
            string period = isHistoryMode ? dgvCharges.CurrentRow.Cells["Период"].Value.ToString() : dtpPeriod.Value.ToString("MMMM yyyy");

            DataRow[] rows = fullData.Select($"Квартира='{apt}' AND Период='{period}'");
            if (rows.Length == 0) rows = fullData.Select($"Квартира='{apt}'");

            string receipt = $"═══════════════════════════════\n" +
                            $"       КВИТАНЦИЯ ОБ ОПЛАТЕ\n" +
                            $"   коммунальных услуг\n" +
                            $"═══════════════════════════════\n" +
                            $"Квартира: {apt}\n" +
                            $"Период: {period}\n" +
                            $"───────────────────────────────\n";
            decimal total = 0;
            foreach (DataRow r in rows)
            {
                receipt += $"{r["Услуга"],-20}: {Convert.ToDecimal(r["Сумма"]),10:N2} руб.  ({r["Оплачено"]})\n";
                total += Convert.ToDecimal(r["Сумма"]);
            }
            receipt += $"───────────────────────────────\n" +
                      $"ИТОГО К ОПЛАТЕ: {total,10:N2} руб.\n" +
                      $"═══════════════════════════════\n" +
                      $"Дата печати: {DateTime.Now:dd.MM.yyyy HH:mm}\n" +
                      $"Бухгалтер: _______________";

            MessageBox.Show(receipt, "Квитанция об оплате коммунальных услуг", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExport_Click(object sender, EventArgs e) { ExportHelper.ExportToExcel(dgvCharges, "Расчет_квартплаты"); }

        private void tbSearch_TextChanged(object sender, EventArgs e)
        {
            if (fullData == null) return;
            string f = tbSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(f)) dgvCharges.DataSource = fullData;
            else { DataView dv = fullData.DefaultView; dv.RowFilter = $"Квартира LIKE '%{f}%' OR Услуга LIKE '%{f}%' OR Оплачено LIKE '%{f}%'"; dgvCharges.DataSource = dv; }
        }
    }
}