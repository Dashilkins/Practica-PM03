using System;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string lastName = tbLastName.Text.Trim();
            string firstName = tbFirstName.Text.Trim();
            string middleName = tbMiddleName.Text.Trim();
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Text.Trim();

            if (string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните обязательные поля (Фамилия, Имя, Логин, Пароль)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Convert.ToInt32(DatabaseHelper.ExecuteScalar($"SELECT COUNT(*) FROM Users WHERE Login='{login}'")) > 0)
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fullName = string.IsNullOrEmpty(middleName) ? $"{lastName} {firstName}" : $"{lastName} {firstName} {middleName}";
            int newId = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT ISNULL(MAX(Id),0)+1 FROM Users"));
            DatabaseHelper.ExecuteNonQuery($"INSERT INTO Users (Id, Login, Password, FullName, Role) VALUES ({newId}, '{login}', '{password}', N'{fullName}', N'Бухгалтер')");

            DatabaseHelper.LogChange(login, "Регистрация нового пользователя", "Users");
            MessageBox.Show("Регистрация успешна!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}