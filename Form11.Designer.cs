using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class SettingsForm
    {
        private GroupBox gbPassword;
        private TextBox tbOldPassword, tbNewPassword, tbConfirmPassword;
        private Button btnChangePassword, btnClose;
        private Label lblOldPass, lblNewPass, lblConfirmPass, lblTitle;

        private void InitializeComponent()
        {
            this.Text = "⚙️ Настройки";
            this.Size = new Size(450, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            lblTitle = new Label();
            lblTitle.Text = "⚙️ Настройки";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;

            // Группа смены пароля
            gbPassword = new GroupBox();
            gbPassword.Text = "🔒 Смена пароля";
            gbPassword.Font = new Font("Arial", 11, FontStyle.Bold);
            gbPassword.ForeColor = Color.FromArgb(44, 62, 80);
            gbPassword.Location = new Point(15, 50);
            gbPassword.Size = new Size(405, 190);

            // Старый пароль
            lblOldPass = new Label();
            lblOldPass.Text = "Старый пароль:";
            lblOldPass.Font = new Font("Arial", 10);
            lblOldPass.Location = new Point(20, 35);
            lblOldPass.AutoSize = true;

            tbOldPassword = new TextBox();
            tbOldPassword.Font = new Font("Arial", 10);
            tbOldPassword.Location = new Point(150, 32);
            tbOldPassword.Size = new Size(230, 23);
            tbOldPassword.PasswordChar = '•';

            // Новый пароль
            lblNewPass = new Label();
            lblNewPass.Text = "Новый пароль:";
            lblNewPass.Font = new Font("Arial", 10);
            lblNewPass.Location = new Point(20, 70);
            lblNewPass.AutoSize = true;

            tbNewPassword = new TextBox();
            tbNewPassword.Font = new Font("Arial", 10);
            tbNewPassword.Location = new Point(150, 67);
            tbNewPassword.Size = new Size(230, 23);
            tbNewPassword.PasswordChar = '•';

            // Подтверждение
            lblConfirmPass = new Label();
            lblConfirmPass.Text = "Подтвердите:";
            lblConfirmPass.Font = new Font("Arial", 10);
            lblConfirmPass.Location = new Point(20, 105);
            lblConfirmPass.AutoSize = true;

            tbConfirmPassword = new TextBox();
            tbConfirmPassword.Font = new Font("Arial", 10);
            tbConfirmPassword.Location = new Point(150, 102);
            tbConfirmPassword.Size = new Size(230, 23);
            tbConfirmPassword.PasswordChar = '•';

            // Кнопка сменить пароль
            btnChangePassword = new Button();
            btnChangePassword.Text = "Сменить пароль";
            btnChangePassword.Font = new Font("Arial", 10, FontStyle.Bold);
            btnChangePassword.Location = new Point(150, 140);
            btnChangePassword.Size = new Size(230, 35);
            btnChangePassword.BackColor = Color.FromArgb(52, 152, 219);
            btnChangePassword.ForeColor = Color.White;
            btnChangePassword.FlatStyle = FlatStyle.Flat;
            btnChangePassword.FlatAppearance.BorderSize = 0;
            btnChangePassword.Cursor = Cursors.Hand;
            btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);

            // Добавляем всё в GroupBox
            gbPassword.Controls.Add(lblOldPass);
            gbPassword.Controls.Add(tbOldPassword);
            gbPassword.Controls.Add(lblNewPass);
            gbPassword.Controls.Add(tbNewPassword);
            gbPassword.Controls.Add(lblConfirmPass);
            gbPassword.Controls.Add(tbConfirmPassword);
            gbPassword.Controls.Add(btnChangePassword);

            // Кнопка Закрыть
            btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.Font = new Font("Arial", 10, FontStyle.Bold);
            btnClose.Size = new Size(405, 35);
            btnClose.Location = new Point(15, 250);
            btnClose.BackColor = Color.FromArgb(149, 165, 166);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Добавляем на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(gbPassword);
            this.Controls.Add(btnClose);
        }
    }
}