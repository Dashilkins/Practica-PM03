using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class PersonsForm
    {
        private DataGridView dgv;
        private GroupBox gbEdit;
        private TextBox tbFullName, tbDocNumber, tbPhone;
        private ComboBox cbPrivilege, cbDocType;
        private Button btnAdd, btnEdit, btnSave, btnCancel, btnDelete, btnExport;

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.Text = "👥 Жильцы";
            this.Size = new Size(900, 610);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Padding = new Padding(15);

            dgv = new DataGridView() { Location = new Point(15, 15), Size = new Size(855, 250) };

            gbEdit = new GroupBox() { Text = "Добавление / редактирование жильца", Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 280), Size = new Size(855, 200) };

            // ФИО
            gbEdit.Controls.Add(new Label() { Text = "ФИО:", Font = new Font("Arial", 10), Location = new Point(20, 30), AutoSize = true });
            tbFullName = new TextBox() { Font = new Font("Arial", 10), Location = new Point(80, 27), Size = new Size(350, 23) };

            // Тип документа
            gbEdit.Controls.Add(new Label() { Text = "Тип документа:", Font = new Font("Arial", 10), Location = new Point(20, 65), AutoSize = true });
            cbDocType = new ComboBox() { Font = new Font("Arial", 10), Location = new Point(140, 62), Size = new Size(180, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            // Номер документа
            gbEdit.Controls.Add(new Label() { Text = "Номер:", Font = new Font("Arial", 10), Location = new Point(330, 65), AutoSize = true });
            tbDocNumber = new TextBox() { Font = new Font("Arial", 10), Location = new Point(390, 62), Size = new Size(170, 23) };

            // Телефон
            gbEdit.Controls.Add(new Label() { Text = "Телефон:", Font = new Font("Arial", 10), Location = new Point(20, 100), AutoSize = true });
            tbPhone = new TextBox() { Font = new Font("Arial", 10), Location = new Point(100, 97), Size = new Size(180, 23) };

            // Льгота
            gbEdit.Controls.Add(new Label() { Text = "Льгота:", Font = new Font("Arial", 10), Location = new Point(300, 100), AutoSize = true });
            cbPrivilege = new ComboBox() { Font = new Font("Arial", 10), Location = new Point(370, 97), Size = new Size(250, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            gbEdit.Controls.Add(tbFullName); gbEdit.Controls.Add(cbDocType); gbEdit.Controls.Add(tbDocNumber);
            gbEdit.Controls.Add(tbPhone); gbEdit.Controls.Add(cbPrivilege);

            // Кнопки справа
            btnSave = new Button() { Text = "💾 Сохранить", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(640, 25), Size = new Size(190, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += btnSave_Click;
            btnCancel = new Button() { Text = "❌ Отмена", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(640, 68), Size = new Size(190, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += btnCancel_Click;
            btnDelete = new Button() { Text = "🗑️ Удалить", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(640, 111), Size = new Size(190, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0; btnDelete.Click += btnDelete_Click;
            gbEdit.Controls.Add(btnSave); gbEdit.Controls.Add(btnCancel); gbEdit.Controls.Add(btnDelete);

            // Кнопки внизу
            btnAdd = new Button() { Text = "➕ Добавить нового жильца", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(15, 495), Size = new Size(380, 45), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0; btnAdd.Click += btnAdd_Click;
            btnEdit = new Button() { Text = "✏️ Редактировать", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(410, 495), Size = new Size(230, 45), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnEdit.FlatAppearance.BorderSize = 0; btnEdit.Click += btnEdit_Click;
            btnExport = new Button() { Text = "📥 Экспорт", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(655, 495), Size = new Size(215, 45), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnExport.FlatAppearance.BorderSize = 0; btnExport.Click += btnExport_Click;

            this.Controls.Add(dgv); this.Controls.Add(gbEdit);
            this.Controls.Add(btnAdd); this.Controls.Add(btnEdit); this.Controls.Add(btnExport);
            this.Load += PersonsForm_Load;
        }
    }
}