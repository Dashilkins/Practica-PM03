using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class ApartmentsForm : Form
    {
        private int editingId = -1;
        private string username;
        private bool isNewRecord = false;

        public ApartmentsForm(string username = "")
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

        private void ApartmentsForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadOwners();
            LockFields();
            tbTotalArea.KeyPress += ValidationHelper.OnlyNumbers;
            tbHeatedArea.KeyPress += ValidationHelper.OnlyNumbers;
            tbResidents.KeyPress += ValidationHelper.OnlyDigits;
        }

        private void LoadData()
        {
            string query = @"SELECT a.Id, ISNULL(a.AccountNumber,'-') AS 'Лицевой счёт', a.Address AS 'Адрес', 
                a.TotalArea AS 'Общая площадь (м²)', a.HeatedArea AS 'Отапливаемая площадь (м²)', 
                a.ResidentsCount AS 'Жильцы', ISNULL(p.FullName,'-') AS 'Владелец'
                FROM Apartments a LEFT JOIN Persons p ON a.OwnerId=p.Id ORDER BY a.Address";
            dgv.DataSource = DatabaseHelper.ExecuteQuery(query);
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

        private void LoadOwners()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Id, FullName FROM Persons ORDER BY FullName");
            cbOwner.DataSource = dt; cbOwner.DisplayMember = "FullName"; cbOwner.ValueMember = "Id";
        }

        private void ClearFields()
        {
            tbAccount.Clear(); tbAddress.Clear(); tbTotalArea.Clear();
            tbHeatedArea.Clear(); tbResidents.Clear();
            editingId = -1; isNewRecord = false;
        }

        private void LockFields()
        {
            tbAccount.ReadOnly = true; tbAddress.ReadOnly = true; tbTotalArea.ReadOnly = true;
            tbHeatedArea.ReadOnly = true; tbResidents.ReadOnly = true; cbOwner.Enabled = false;
            Color c = Color.FromArgb(236, 240, 241);
            tbAccount.BackColor = c; tbAddress.BackColor = c; tbTotalArea.BackColor = c;
            tbHeatedArea.BackColor = c; tbResidents.BackColor = c;
            btnSave.Enabled = false; btnDelete.Enabled = false; btnCancel.Enabled = false;
        }

        private void UnlockFields()
        {
            tbAccount.ReadOnly = false; tbAddress.ReadOnly = false; tbTotalArea.ReadOnly = false;
            tbHeatedArea.ReadOnly = false; tbResidents.ReadOnly = false; cbOwner.Enabled = true;
            Color c = Color.White;
            tbAccount.BackColor = c; tbAddress.BackColor = c; tbTotalArea.BackColor = c;
            tbHeatedArea.BackColor = c; tbResidents.BackColor = c;
            btnSave.Enabled = true; btnDelete.Enabled = true; btnCancel.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            UnlockFields();
            isNewRecord = true;
            btnEdit.Enabled = false;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false; // Нельзя удалить новую запись
            tbAddress.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите квартиру!"); return; }
            editingId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM Apartments WHERE Id={editingId}");
            if (dt.Rows.Count > 0)
            {
                tbAccount.Text = dt.Rows[0]["AccountNumber"]?.ToString() ?? "";
                tbAddress.Text = dt.Rows[0]["Address"].ToString();
                tbTotalArea.Text = dt.Rows[0]["TotalArea"].ToString();
                tbHeatedArea.Text = dt.Rows[0]["HeatedArea"].ToString();
                tbResidents.Text = dt.Rows[0]["ResidentsCount"].ToString();
                if (dt.Rows[0]["OwnerId"] != DBNull.Value)
                    try { cbOwner.SelectedValue = dt.Rows[0]["OwnerId"]; } catch { }
                UnlockFields();
                isNewRecord = false;
                btnEdit.Enabled = false;
                btnAdd.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbAddress.Text)) { MessageBox.Show("Введите адрес!"); return; }
            string owner = cbOwner.SelectedValue?.ToString() ?? "NULL";

            if (isNewRecord)
            {
                int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Apartments"));
                string account = string.IsNullOrWhiteSpace(tbAccount.Text) ? "NULL" : $"N'{tbAccount.Text}'";
                DatabaseHelper.ExecuteNonQuery($@"INSERT INTO Apartments (Id, AccountNumber, Address, TotalArea, HeatedArea, ResidentsCount, OwnerId) 
                    VALUES ({newId}, {account}, N'{tbAddress.Text.Replace("'", "''")}', {tbTotalArea.Text.Replace(",", ".")}, {tbHeatedArea.Text.Replace(",", ".")}, {tbResidents.Text}, {owner})");
                DatabaseHelper.LogChange(username, "Добавление новой квартиры", "Apartments");
                MessageBox.Show("Квартира добавлена!");
            }
            else
            {
                if (editingId == -1) return;
                DatabaseHelper.ExecuteNonQuery($@"UPDATE Apartments SET AccountNumber=N'{tbAccount.Text.Replace("'", "''")}', Address=N'{tbAddress.Text.Replace("'", "''")}', TotalArea={tbTotalArea.Text.Replace(",", ".")}, HeatedArea={tbHeatedArea.Text.Replace(",", ".")}, ResidentsCount={tbResidents.Text}, OwnerId={owner} WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Изменение квартиры ID={editingId}", "Apartments");
                MessageBox.Show("Сохранено!");
            }

            LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e) { LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true; }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (editingId == -1) return;
            if (MessageBox.Show("Удалить квартиру? Все начисления будут удалены!", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Charges WHERE ApartmentId={editingId}");
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Residences WHERE ApartmentId={editingId}");
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Apartments WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Удаление квартиры ID={editingId}", "Apartments");
                LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
                MessageBox.Show("Удалено!");
            }
        }

        private void btnExport_Click(object sender, EventArgs e) { ExportHelper.ExportToExcel(dgv, "Квартиры"); }
    }
}