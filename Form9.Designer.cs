using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class RegisterForm
    {
        private Label lblTitle, lblLastName, lblFirstName, lblMiddleName, lblLogin, lblPassword;
        private TextBox tbLastName, tbFirstName, tbMiddleName, tbLogin, tbPassword;
        private Button btnRegister, btnCancel;

        private void InitializeComponent()
        {
            lblTitle = new Label() { Text = "Регистрация нового пользователя", Font = new Font("Arial", 14, FontStyle.Bold), ForeColor = Color.FromArgb(52, 73, 94), Location = new Point(20, 15), Size = new Size(400, 25) };

            int y = 55;
            lblLastName = new Label() { Text = "Фамилия:*", Location = new Point(20, y), AutoSize = true };
            tbLastName = new TextBox() { Location = new Point(130, y - 3), Size = new Size(250, 22) };
            y += 35; lblFirstName = new Label() { Text = "Имя:*", Location = new Point(20, y), AutoSize = true };
            tbFirstName = new TextBox() { Location = new Point(130, y - 3), Size = new Size(250, 22) };
            y += 35; lblMiddleName = new Label() { Text = "Отчество:", Location = new Point(20, y), AutoSize = true };
            tbMiddleName = new TextBox() { Location = new Point(130, y - 3), Size = new Size(250, 22) };
            y += 40; lblLogin = new Label() { Text = "Логин:*", Location = new Point(20, y), AutoSize = true };
            tbLogin = new TextBox() { Location = new Point(130, y - 3), Size = new Size(250, 22) };
            y += 35; lblPassword = new Label() { Text = "Пароль:*", Location = new Point(20, y), AutoSize = true };
            tbPassword = new TextBox() { Location = new Point(130, y - 3), Size = new Size(250, 22), PasswordChar = '•' };

            btnRegister = new Button() { Text = "Зарегистрироваться", Location = new Point(20, 250), Size = new Size(360, 38), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += btnRegister_Click;

            btnCancel = new Button() { Text = "Отмена", Location = new Point(20, 295), Size = new Size(360, 32), FlatStyle = FlatStyle.Flat };
            btnCancel.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { lblTitle, lblLastName, tbLastName, lblFirstName, tbFirstName, lblMiddleName, tbMiddleName, lblLogin, tbLogin, lblPassword, tbPassword, btnRegister, btnCancel });
            Text = "Регистрация"; Size = new Size(420, 380); StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; BackColor = Color.White;
        }
    }
}