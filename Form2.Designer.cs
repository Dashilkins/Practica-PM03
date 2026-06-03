using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class ApartmentsForm
    {
        private DataGridView dgv;
        private GroupBox gbEdit;
        private TextBox tbAccount, tbAddress, tbTotalArea, tbHeatedArea, tbResidents;
        private ComboBox cbOwner;
        private Button btnAdd, btnEdit, btnSave, btnCancel, btnDelete, btnExport;

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.Text = "🏢 Квартиры";
            this.Size = new Size(950, 620);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Padding = new Padding(15);

            dgv = new DataGridView() { Location = new Point(15, 15), Size = new Size(905, 280) };

            gbEdit = new GroupBox() { Text = "Добавление / редактирование квартиры", Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 310), Size = new Size(905, 170) };

            // Лицевой счёт
            gbEdit.Controls.Add(new Label() { Text = "Лицевой счёт:", Font = new Font("Arial", 10), Location = new Point(20, 30), AutoSize = true });
            tbAccount = new TextBox() { Font = new Font("Arial", 10), Location = new Point(130, 27), Size = new Size(120, 23) };

            // Адрес
            gbEdit.Controls.Add(new Label() { Text = "Адрес:", Font = new Font("Arial", 10), Location = new Point(20, 65), AutoSize = true });
            tbAddress = new TextBox() { Font = new Font("Arial", 10), Location = new Point(80, 62), Size = new Size(500, 23) };

            // Общая площадь
            gbEdit.Controls.Add(new Label() { Text = "Общая площадь (м²):", Font = new Font("Arial", 10), Location = new Point(20, 100), AutoSize = true });
            tbTotalArea = new TextBox() { Font = new Font("Arial", 10), Location = new Point(180, 97), Size = new Size(80, 23) };

            // Отапливаемая
            gbEdit.Controls.Add(new Label() { Text = "Отапливаемая (м²):", Font = new Font("Arial", 10), Location = new Point(280, 100), AutoSize = true });
            tbHeatedArea = new TextBox() { Font = new Font("Arial", 10), Location = new Point(420, 97), Size = new Size(80, 23) };

            // Жильцы
            gbEdit.Controls.Add(new Label() { Text = "Жильцов:", Font = new Font("Arial", 10), Location = new Point(20, 135), AutoSize = true });
            tbResidents = new TextBox() { Font = new Font("Arial", 10), Location = new Point(100, 132), Size = new Size(60, 23) };

            // Владелец
            gbEdit.Controls.Add(new Label() { Text = "Владелец:", Font = new Font("Arial", 10), Location = new Point(180, 135), AutoSize = true });
            cbOwner = new ComboBox() { Font = new Font("Arial", 10), Location = new Point(260, 132), Size = new Size(320, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            gbEdit.Controls.Add(tbAccount); gbEdit.Controls.Add(tbAddress); gbEdit.Controls.Add(tbTotalArea);
            gbEdit.Controls.Add(tbHeatedArea); gbEdit.Controls.Add(tbResidents); gbEdit.Controls.Add(cbOwner);

            // Кнопки справа
            btnSave = new Button() { Text = "💾 Сохранить", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(650, 25), Size = new Size(230, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += btnSave_Click;
            btnCancel = new Button() { Text = "❌ Отмена", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(650, 68), Size = new Size(230, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += btnCancel_Click;
            btnDelete = new Button() { Text = "🗑️ Удалить", Font = new Font("Arial", 10, FontStyle.Bold), Location = new Point(650, 111), Size = new Size(230, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0; btnDelete.Click += btnDelete_Click;
            gbEdit.Controls.Add(btnSave); gbEdit.Controls.Add(btnCancel); gbEdit.Controls.Add(btnDelete);

            // Кнопки внизу
            btnAdd = new Button() { Text = "➕ Добавить новую квартиру", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(15, 495), Size = new Size(400, 45), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0; btnAdd.Click += btnAdd_Click;
            btnEdit = new Button() { Text = "✏️ Редактировать", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(430, 495), Size = new Size(230, 45), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnEdit.FlatAppearance.BorderSize = 0; btnEdit.Click += btnEdit_Click;
            btnExport = new Button() { Text = "📥 Экспорт", Font = new Font("Arial", 11, FontStyle.Bold), Location = new Point(675, 495), Size = new Size(245, 45), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnExport.FlatAppearance.BorderSize = 0; btnExport.Click += btnExport_Click;

            this.Controls.Add(dgv); this.Controls.Add(gbEdit);
            this.Controls.Add(btnAdd); this.Controls.Add(btnEdit); this.Controls.Add(btnExport);
            this.Load += ApartmentsForm_Load;
        }
    }
}