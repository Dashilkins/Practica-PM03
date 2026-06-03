using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class PersonsForm : Form
    {
        private int editingId = -1;
        private string username;
        private bool isNewRecord = false;

        public PersonsForm(string username = "")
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

        private void PersonsForm_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadPrivileges();
            LoadDocumentTypes();
            LockFields();
        }

        private void LoadData()
        {
            dgv.DataSource = DatabaseHelper.ExecuteQuery(@"SELECT p.Id, p.FullName AS 'ФИО', ISNULL(p.DocumentType,'-') AS 'Тип документа', ISNULL(p.DocumentNumber,'-') AS 'Номер документа', ISNULL(p.PhoneNumber,'-') AS 'Телефон', ISNULL(pr.Name,'-') AS 'Льгота' FROM Persons p LEFT JOIN Privileges pr ON p.PrivilegeId=pr.Id ORDER BY p.FullName");
            dgv.Columns["Id"].Visible = false; dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true; dgv.AllowUserToAddRows = false; dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.BackgroundColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgv.RowTemplate.Height = 28; dgv.EnableHeadersVisualStyles = false;
        }

        private void LoadPrivileges()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Privileges ORDER BY Name");
            cbPrivilege.DataSource = dt; cbPrivilege.DisplayMember = "Name"; cbPrivilege.ValueMember = "Id";
        }

        private void LoadDocumentTypes()
        {
            cbDocType.Items.Clear();
            cbDocType.Items.Add("Паспорт");
            cbDocType.Items.Add("Военный билет");
            cbDocType.Items.Add("Свидетельство о рождении");
            cbDocType.Items.Add("Справка о льготах");
            cbDocType.Items.Add("Иной документ");
            cbDocType.SelectedIndex = 0;
        }

        private void ClearFields()
        {
            tbFullName.Clear(); tbDocNumber.Clear(); tbPhone.Clear();
            cbDocType.SelectedIndex = 0;
            editingId = -1; isNewRecord = false;
        }

        private void LockFields()
        {
            tbFullName.ReadOnly = true; tbDocNumber.ReadOnly = true; tbPhone.ReadOnly = true;
            cbPrivilege.Enabled = false; cbDocType.Enabled = false;
            Color c = Color.FromArgb(236, 240, 241);
            tbFullName.BackColor = c; tbDocNumber.BackColor = c; tbPhone.BackColor = c;
            btnSave.Enabled = false; btnDelete.Enabled = false; btnCancel.Enabled = false;
        }

        private void UnlockFields()
        {
            tbFullName.ReadOnly = false; tbDocNumber.ReadOnly = false; tbPhone.ReadOnly = false;
            cbPrivilege.Enabled = true; cbDocType.Enabled = true;
            tbFullName.BackColor = Color.White; tbDocNumber.BackColor = Color.White; tbPhone.BackColor = Color.White;
            btnSave.Enabled = true; btnDelete.Enabled = true; btnCancel.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearFields(); UnlockFields();
            isNewRecord = true; btnEdit.Enabled = false; btnAdd.Enabled = false; btnDelete.Enabled = false;
            tbFullName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) { MessageBox.Show("Выберите жильца!"); return; }
            editingId = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM Persons WHERE Id={editingId}");
            if (dt.Rows.Count > 0)
            {
                tbFullName.Text = dt.Rows[0]["FullName"].ToString();
                tbDocNumber.Text = dt.Rows[0]["DocumentNumber"]?.ToString() ?? "";
                tbPhone.Text = dt.Rows[0]["PhoneNumber"]?.ToString() ?? "";
                string docType = dt.Rows[0]["DocumentType"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(docType)) cbDocType.Text = docType;
                if (dt.Rows[0]["PrivilegeId"] != DBNull.Value)
                    try { cbPrivilege.SelectedValue = dt.Rows[0]["PrivilegeId"]; } catch { }
                UnlockFields(); isNewRecord = false; btnEdit.Enabled = false; btnAdd.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text)) { MessageBox.Show("Введите ФИО!"); return; }
            string priv = cbPrivilege.SelectedValue?.ToString() ?? "NULL";
            string docType = cbDocType.Text;

            if (isNewRecord)
            {
                int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Persons"));
                DatabaseHelper.ExecuteNonQuery($"INSERT INTO Persons (Id, FullName, DocumentType, DocumentNumber, PhoneNumber, PrivilegeId) VALUES ({newId}, N'{tbFullName.Text.Replace("'", "''")}', N'{docType}', N'{tbDocNumber.Text}', N'{tbPhone.Text}', {priv})");
                DatabaseHelper.LogChange(username, "Добавление нового жильца", "Persons");
                MessageBox.Show("Жилец добавлен!");
            }
            else
            {
                if (editingId == -1) return;
                DatabaseHelper.ExecuteNonQuery($"UPDATE Persons SET FullName=N'{tbFullName.Text.Replace("'", "''")}', DocumentType=N'{docType}', DocumentNumber=N'{tbDocNumber.Text}', PhoneNumber=N'{tbPhone.Text}', PrivilegeId={priv} WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Изменение жильца ID={editingId}", "Persons");
                MessageBox.Show("Сохранено!");
            }
            LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e) { LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true; }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (editingId == -1) return;
            if (MessageBox.Show("Удалить жильца?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Residences WHERE PersonId={editingId}");
                DatabaseHelper.ExecuteNonQuery($"UPDATE Apartments SET OwnerId=NULL WHERE OwnerId={editingId}");
                DatabaseHelper.ExecuteNonQuery($"DELETE FROM Persons WHERE Id={editingId}");
                DatabaseHelper.LogChange(username, $"Удаление жильца ID={editingId}", "Persons");
                LoadData(); LockFields(); ClearFields(); btnEdit.Enabled = true; btnAdd.Enabled = true;
                MessageBox.Show("Удалено!");
            }
        }

        private void btnExport_Click(object sender, EventArgs e) { ExportHelper.ExportToExcel(dgv, "Жильцы"); }
    }
}