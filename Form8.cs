using System;
using System.Data;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }

        private void tbPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter) Login();
        }

        private void Login()
        {
            string login = tbLogin.Text.Trim();
            string password = tbPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable dt = DatabaseHelper.ExecuteQuery($"SELECT * FROM Users WHERE Login='{login}' AND Password='{password}'");

            if (dt.Rows.Count > 0)
            {
                string fullName = dt.Rows[0]["FullName"]?.ToString() ?? "Пользователь";
                string role = dt.Rows[0]["Role"]?.ToString() ?? "Бухгалтер";
                string username = dt.Rows[0]["Login"].ToString();

                string[] parts = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string lastName = parts.Length > 0 ? parts[0] : "";
                string firstName = parts.Length > 1 ? parts[1] : "";
                string middleName = parts.Length > 2 ? parts[2] : "";

                // Проверка должников
                int debtors = DatabaseHelper.GetDebtorsCount();
                if (debtors > 0)
                    MessageBox.Show($"⚠️ Внимание! Есть {debtors} квартир(ы) с задолженностью!", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                this.Hide();
                MainForm main = new MainForm(lastName, firstName, middleName, role, username);
                main.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbPassword.Clear();
                tbPassword.Focus();
            }
        }

        private void llRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new RegisterForm().ShowDialog();
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            new HelpForm().ShowDialog();
        }
    }
}