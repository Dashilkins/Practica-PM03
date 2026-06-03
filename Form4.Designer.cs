using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class PrivilegesForm
    {
        private DataGridView dgv;
        private GroupBox gbEdit;
        private TextBox tbName, tbDiscount, tbDescription;
        private Button btnAdd, btnEdit, btnSave, btnCancel, btnDelete, btnExport;

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.Text = "🎫 Льготы";
            this.Size = new Size(750, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Padding = new Padding(15);

            dgv = new DataGridView();
            dgv.Location = new Point(15, 15);
            dgv.Size = new Size(705, 220);

            gbEdit = new GroupBox();
            gbEdit.Text = "Добавление / редактирование льготы";
            gbEdit.Font = new Font("Arial", 11, FontStyle.Bold);
            gbEdit.ForeColor = Color.FromArgb(44, 62, 80);
            gbEdit.Location = new Point(15, 250);
            gbEdit.Size = new Size(705, 180);

            // Наименование
            gbEdit.Controls.Add(new Label() { Text = "Наименование:", Font = new Font("Arial", 10), Location = new Point(20, 30), AutoSize = true });
            tbName = new TextBox() { Font = new Font("Arial", 10), Location = new Point(140, 27), Size = new Size(350, 23) };

            // Скидка
            gbEdit.Controls.Add(new Label() { Text = "Скидка (%):", Font = new Font("Arial", 10), Location = new Point(20, 65), AutoSize = true });
            tbDiscount = new TextBox() { Font = new Font("Arial", 10), Location = new Point(140, 62), Size = new Size(80, 23) };

            // Описание
            gbEdit.Controls.Add(new Label() { Text = "Описание:", Font = new Font("Arial", 10), Location = new Point(20, 100), AutoSize = true });
            tbDescription = new TextBox() { Font = new Font("Arial", 10), Location = new Point(140, 97), Size = new Size(350, 23) };

            gbEdit.Controls.Add(tbName);
            gbEdit.Controls.Add(tbDiscount);
            gbEdit.Controls.Add(tbDescription);

            // Кнопки справа
            btnSave = new Button() { Text = "💾 Сохранить", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(510, 25), Size = new Size(175, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += btnSave_Click;

            btnCancel = new Button() { Text = "❌ Отмена", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(510, 68), Size = new Size(175, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += btnCancel_Click;

            btnDelete = new Button() { Text = "🗑️ Удалить", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(510, 111), Size = new Size(175, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0; btnDelete.Click += btnDelete_Click;

            gbEdit.Controls.Add(btnSave);
            gbEdit.Controls.Add(btnCancel);
            gbEdit.Controls.Add(btnDelete);

            // Кнопки внизу
            btnAdd = new Button() { Text = "➕ Добавить новую льготу", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(15, 445), Size = new Size(350, 45), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0; btnAdd.Click += btnAdd_Click;

            btnEdit = new Button() { Text = "✏️ Редактировать", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(380, 445), Size = new Size(150, 45), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnEdit.FlatAppearance.BorderSize = 0; btnEdit.Click += btnEdit_Click;

            btnExport = new Button() { Text = "📥 Экспорт", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(545, 445), Size = new Size(175, 45), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnExport.FlatAppearance.BorderSize = 0; btnExport.Click += btnExport_Click;

            this.Controls.Add(dgv);
            this.Controls.Add(gbEdit);
            this.Controls.Add(btnAdd);
            this.Controls.Add(btnEdit);
            this.Controls.Add(btnExport);
            this.Load += PrivilegesForm_Load;
        }
    }
}