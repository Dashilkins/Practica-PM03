using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class ServicesForm : Form
    {
        private int editingId = -1;
        private string username;

        public ServicesForm(string username = "")
        {
            InitializeComponent();
            this.username = username;
            this.KeyPreview = true;
            this.KeyDown += Form_KeyDown;
        }

        private void Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.S) { if (btnSave.Enabled) btnSave.PerformClick(); e.Handled = true; }
            if (e.Control && e.KeyCode == Keys.E) { if (btnEdit.Enabled) btnEdit.PerformClick(); e.Handled = true; }
            if (e.KeyCode == Keys.Escape) { if (btnCancel.Enabled) btnCancel.PerformClick(); e.Handled = true; }
        }

        private void ServicesForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadCalcTypes();
            LockFields();
            tbTariff.KeyPress += ValidationHelper.OnlyNumbers;
        }

        private void LoadData()
        {
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT Id, Name AS 'Наименование услуги', Unit AS 'Единица измерения', CurrentTariff AS 'Тариф (руб.)', CalculationType AS 'Тип расчета' FROM Services ORDER BY Name");
            dgv.Columns["Id"].Visible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true; dgv.AllowUserToAddRows = false; dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.BackgroundColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.RowTemplate.Height = 28;
            dgv.EnableHeadersVisualStyles = false;
        }

        private void LoadCalcTypes()
        {
            cbCalcType.Items.Clear();
            cbCalcType.Items.Add("За площадь (per_area)");
            cbCalcType.Items.Add("За человека (per_person)");
            cbCalcType.Items.Add("За квартиру (per_apartment)");
        }

        private void ClearFields() { tbName.Clear(); tbUnit.Clear(); tbTariff.Clear(); cbCalcType.SelectedIndex = -1; editingId = -1; }

        private void LockFields()
        {
            tbName.ReadOnly = true; tbUnit.ReadOnly = true; tbTariff.ReadOnly = true; cbCalcType.Enabled = false;
            Color c = Color.FromArgb(236, 240, 241);
            tbName.BackColor = c; tbUnit.BackColor = c; tbTariff.BackColor = c;
            btnSave.Enabled = false; btnDelete.Enabled = false; btnCancel.Enabled = false;
        }

        private void UnlockFields()
        {
            tbName.ReadOnly = false; tbUnit.ReadOnly = false; tbTariff.ReadOnly = false; cbCalcType.Enabled = true;
            tbName.BackColor = Color.White; tbUnit.BackColor = Color.White; tbTariff.BackColor = Color.White;
            btnSave.Enabled = true; btnDelete.Enabled = true; btnCancel.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields(); UnlockFields(); btnEdit.Enabled = false; btnAdd.Enabled = false; btnDelete.Enabled = false;
            editingId = -1;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите услугу!"); return; }
            editingId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM Services WHERE Id={editingId}");
            if (dt.Rows.Count > 0)
            {
                tbName.Text = dt.Rows[0]["Name"].ToString();
                tbUnit.Text = dt.Rows[0]["Unit"]?.ToString() ?? "";
                tbTariff.Text = dt.Rows[0]["CurrentTariff"].ToString();
                string ct = dt.Rows[0]["CalculationType"].ToString();
                if (ct == "per_area") cbCalcType.SelectedIndex = 0;
                else if (ct == "per_person") cbCalcType.SelectedIndex = 1;
                else cbCalcType.SelectedIndex = 2;
                UnlockFields(); btnEdit.Enabled = false; btnAdd.Enabled = false;
            }
        }

        private string GetCalcType()
        {
            if (cbCalcType.SelectedIndex == 0) return "per_area";
            if (cbCalcType.SelectedIndex == 1) return "per_person";
            return "per_apartment";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text)) { MessageBox.Show("Введите наименование!"); return; }
            string tariff = string.IsNullOrWhiteSpace(tbTariff.Text) ? "0" : tbTariff.Text.Replace(",", ".");
            string unit = string.IsNullOrWhiteSpace(tbUnit.Text) ? "NULL" : $"N'{tbUnit.Text}'";
            string calcType = GetCalcType();

            if (editingId == -1)
            {
                int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Services"));
                DatabaseHelper.ExecuteNonQuery($"INSERT INTO Services (Id, Name, Unit, CurrentTariff, CalculationType) VALUES ({newId}, N'{tbName.Text.Replace("'", "''")}', {unit}, {tariff}, '{calcType}')");
                DatabaseHelper.LogChange(username, "Добавление новой услуги", "Services");
                MessageBox.Show("Услуга добавлена!");
            }
            else
            {
                DatabaseHelper.ExecuteNonQuery($"UPDATE Services SET Name=N'{tbName.Text.Replace("'", "''")}', Unit={unit}, CurrentTariff={tariff}, CalculationType='{calcType}' WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Изменение услуги ID={editingId}", "Services");
                MessageBox.Show("Сохранено!");
            }
            LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e) { LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true; }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (editingId == -1) return;
            if (MessageBox.Show("Удалить услугу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Charges WHERE ServiceId={editingId}");
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Services WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Удаление услуги ID={editingId}", "Services");
                LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
                MessageBox.Show("Удалено!");
            }
        }

        private void btnExport_Click(object sender, EventArgs e) { ExportHelper.ExportToExcel(dgv, "Услуги"); }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV файлы|*.csv";
            ofd.Title = "Выберите файл для импорта услуг";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = System.IO.File.ReadAllLines(ofd.FileName, System.Text.Encoding.UTF8);
                    int count = 0;
                    for (int i = 1; i < lines.Length; i++) // Пропускаем заголовок
                    {
                        string[] cols = lines[i].Split(';');
                        if (cols.Length >= 4)
                        {
                            string name = cols[0].Trim();
                            string unit = cols[1].Trim();
                            string tariff = cols[2].Trim().Replace(",", ".");
                            string calcType = cols[3].Trim();
                            if (!string.IsNullOrEmpty(name))
                            {
                                int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Services"));
                                DatabaseHelper.ExecuteNonQuery($"INSERT INTO Services (Id, Name, Unit, CurrentTariff, CalculationType) VALUES ({newId}, N'{name.Replace("'", "''")}', N'{unit}', {tariff}, '{calcType}')");
                                count++;
                            }
                        }
                    }
                    LoadData();
                    DatabaseHelper.LogChange(username, $"Импорт {count} услуг из CSV", "Services");
                    MessageBox.Show($"Импортировано услуг: {count}", "Импорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Ошибка импорта: " + ex.Message); }
            }
        }
    }
}