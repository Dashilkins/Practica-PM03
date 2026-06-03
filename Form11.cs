using System;
using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class SettingsForm : Form
    {
        private string currentUser;

        public SettingsForm(string username)
        {
            InitializeComponent();
            currentUser = username;
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPass = tbOldPassword.Text.Trim();
            string newPass = tbNewPassword.Text.Trim();
            string confirmPass = tbConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("Новые пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object count = DatabaseHelper.ExecuteScalar($"SELECT COUNT(*) FROM Users WHERE Login='{currentUser}' AND Password='{oldPass}'");

            if (Convert.ToInt32(count) > 0)
            {
                DatabaseHelper.ExecuteNonQuery($"UPDATE Users SET Password='{newPass}' WHERE Login='{currentUser}'");
                DatabaseHelper.LogChange(currentUser, "Смена пароля", "Users");
                MessageBox.Show("Пароль успешно изменён!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tbOldPassword.Clear();
                tbNewPassword.Clear();
                tbConfirmPassword.Clear();
            }
            else
            {
                MessageBox.Show("Неверный старый пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}