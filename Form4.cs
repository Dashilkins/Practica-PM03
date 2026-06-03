using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class PrivilegesForm : Form
    {
        private int editingId = -1;
        private string username;
        private bool isNewRecord = false;

        public PrivilegesForm(string username = "")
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

        private void PrivilegesForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LockFields();
            tbDiscount.KeyPress += ValidationHelper.OnlyNumbers;
        }

        private void LoadData()
        {
            dgv.DataSource = DatabaseHelper.ExecuteQuery("SELECT Id, Name AS 'Наименование', DiscountPercent AS 'Скидка (%)', ISNULL(Description,'-') AS 'Описание' FROM Privileges ORDER BY Name");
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

        private void ClearFields()
        {
            tbName.Clear(); tbDiscount.Clear(); tbDescription.Clear();
            editingId = -1; isNewRecord = false;
        }

        private void LockFields()
        {
            tbName.ReadOnly = true; tbDiscount.ReadOnly = true; tbDescription.ReadOnly = true;
            Color c = Color.FromArgb(236, 240, 241);
            tbName.BackColor = c; tbDiscount.BackColor = c; tbDescription.BackColor = c;
            btnSave.Enabled = false; btnDelete.Enabled = false; btnCancel.Enabled = false;
        }

        private void UnlockFields()
        {
            tbName.ReadOnly = false; tbDiscount.ReadOnly = false; tbDescription.ReadOnly = false;
            tbName.BackColor = Color.White; tbDiscount.BackColor = Color.White; tbDescription.BackColor = Color.White;
            btnSave.Enabled = true; btnDelete.Enabled = true; btnCancel.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields();
            UnlockFields();
            isNewRecord = true;
            btnEdit.Enabled = false;
            btnAdd.Enabled = false;
            btnDelete.Enabled = false;
            tbName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите льготу!"); return; }
            editingId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM Privileges WHERE Id={editingId}");
            if (dt.Rows.Count > 0)
            {
                tbName.Text = dt.Rows[0]["Name"].ToString();
                tbDiscount.Text = dt.Rows[0]["DiscountPercent"].ToString();
                tbDescription.Text = dt.Rows[0]["Description"]?.ToString() ?? "";
                UnlockFields();
                isNewRecord = false;
                btnEdit.Enabled = false;
                btnAdd.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text)) { MessageBox.Show("Введите наименование!"); return; }
            string discount = string.IsNullOrWhiteSpace(tbDiscount.Text) ? "0" : tbDiscount.Text.Replace(",", ".");
            string desc = string.IsNullOrWhiteSpace(tbDescription.Text) ? "NULL" : $"N'{tbDescription.Text.Replace("'", "''")}'";

            if (isNewRecord)
            {
                int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Privileges"));
                DatabaseHelper.ExecuteNonQuery($"INSERT INTO Privileges (Id, Name, DiscountPercent, Description) VALUES ({newId}, N'{tbName.Text.Replace("'", "''")}', {discount}, {desc})");
                DatabaseHelper.LogChange(username, "Добавление новой льготы", "Privileges");
                MessageBox.Show("Льгота добавлена!");
            }
            else
            {
                if (editingId == -1) return;
                DatabaseHelper.ExecuteNonQuery($"UPDATE Privileges SET Name=N'{tbName.Text.Replace("'", "''")}', DiscountPercent={discount}, Description={desc} WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Изменение льготы ID={editingId}", "Privileges");
                MessageBox.Show("Сохранено!");
            }

            LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e) { LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true; }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (editingId == -1) return;
            if (MessageBox.Show("Удалить льготу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery($"UPDATE Persons SET PrivilegeId=NULL WHERE PrivilegeId={editingId}");
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Privileges WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Удаление льготы ID={editingId}", "Privileges");
                LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
                MessageBox.Show("Удалено!");
            }
        }

        private void btnExport_Click(object sender, EventArgs e) { ExportHelper.ExportToExcel(dgv, "Льготы"); }
    }
}