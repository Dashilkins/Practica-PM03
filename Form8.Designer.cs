using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class LoginForm
    {
        private Panel panelTop;
        private Label lblTitle, lblSubtitle, lblLogin, lblPassword, lblCopyright;
        private TextBox tbLogin, tbPassword;
        private Button btnLogin, btnHelp;
        private LinkLabel llRegister;

        private void InitializeComponent()
        {
            panelTop = new Panel() { BackColor = Color.FromArgb(52, 73, 94), Dock = DockStyle.Top, Height = 100 };
            lblTitle = new Label() { Text = "АИС \"ЖилКомУчет\"", Font = new Font("Arial", 24, FontStyle.Bold), ForeColor = Color.White, Location = new Point(40, 20), AutoSize = true };
            lblSubtitle = new Label() { Text = "Система учета жилищно-коммунальных услуг", Font = new Font("Arial", 9), ForeColor = Color.FromArgb(189, 195, 199), Location = new Point(40, 55), AutoSize = true };
            btnHelp = new Button() { Text = "?", Size = new Size(30, 30), Location = new Point(370, 5), BackColor = Color.Transparent, ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnHelp.FlatAppearance.BorderSize = 0;
            btnHelp.Click += (s, e) => new HelpForm().ShowDialog();
            panelTop.Controls.AddRange(new Control[] { lblTitle, lblSubtitle, btnHelp });

            lblLogin = new Label() { Text = "Логин:", Font = new Font("Arial", 10), Location = new Point(60, 140), AutoSize = true };
            tbLogin = new TextBox() { Font = new Font("Arial", 10), Location = new Point(130, 137), Size = new Size(230, 23), BorderStyle = BorderStyle.FixedSingle };

            lblPassword = new Label() { Text = "Пароль:", Font = new Font("Arial", 10), Location = new Point(60, 180), AutoSize = true };
            tbPassword = new TextBox() { Font = new Font("Arial", 10), Location = new Point(130, 177), Size = new Size(230, 23), PasswordChar = '•', BorderStyle = BorderStyle.FixedSingle };
            tbPassword.KeyPress += tbPassword_KeyPress;

            btnLogin = new Button() { Text = "Войти в систему", Location = new Point(130, 220), Size = new Size(230, 38), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;

            llRegister = new LinkLabel() { Text = "Создать учетную запись", Font = new Font("Arial", 9), Location = new Point(130, 265), AutoSize = true };
            llRegister.Click += (s, e) => new RegisterForm().ShowDialog();

            lblCopyright = new Label() { Text = "© Головченко Дарья, группа 1235с9-1, 2026", Dock = DockStyle.Bottom, TextAlign = ContentAlignment.MiddleCenter, Height = 35, Font = new Font("Arial", 8), ForeColor = Color.FromArgb(127, 140, 141) };

            Controls.AddRange(new Control[] { llRegister, btnLogin, tbPassword, tbLogin, lblPassword, lblLogin, panelTop, lblCopyright });
            Text = "АИС \"ЖилКомУчет\" — Вход";
            Size = new Size(420, 400);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;
        }
    }
}