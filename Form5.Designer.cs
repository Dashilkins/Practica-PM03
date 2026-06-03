using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class ServicesForm
    {
        private DataGridView dgv;
        private GroupBox gbEdit;
        private TextBox tbName, tbUnit, tbTariff;
        private ComboBox cbCalcType;
        private Button btnAdd, btnEdit, btnSave, btnCancel, btnDelete, btnExport, btnImport;

        private void InitializeComponent()
        {
            BackColor = Color.FromArgb(236, 240, 241);
            Text = "🔧 Услуги и тарифы";
            Size = new Size(850, 600);
            StartPosition = FormStartPosition.CenterParent;
            Padding = new Padding(15);

            dgv = new DataGridView() { Location = new Point(15, 15), Size = new Size(805, 220) };

            gbEdit = new GroupBox() { Text = "Добавление / редактирование услуги", Font = new Font("Arial", 11, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 250), Size = new Size(805, 200) };

            gbEdit.Controls.Add(new Label() { Text = "Наименование:", Location = new Point(20, 30), AutoSize = true, Font = new Font("Arial", 10) });
            tbName = new TextBox() { Location = new Point(150, 27), Size = new Size(400, 23), Font = new Font("Arial", 10) };
            gbEdit.Controls.Add(new Label() { Text = "Ед. измерения:", Location = new Point(20, 65), AutoSize = true, Font = new Font("Arial", 10) });
            tbUnit = new TextBox() { Location = new Point(150, 62), Size = new Size(150, 23), Font = new Font("Arial", 10) };
            gbEdit.Controls.Add(new Label() { Text = "Тариф (руб.):", Location = new Point(320, 65), AutoSize = true, Font = new Font("Arial", 10) });
            tbTariff = new TextBox() { Location = new Point(410, 62), Size = new Size(100, 23), Font = new Font("Arial", 10) };
            gbEdit.Controls.Add(new Label() { Text = "Тип расчета:", Location = new Point(20, 100), AutoSize = true, Font = new Font("Arial", 10) });
            cbCalcType = new ComboBox() { Location = new Point(150, 97), Size = new Size(300, 23), Font = new Font("Arial", 10), DropDownStyle = ComboBoxStyle.DropDownList };

            gbEdit.Controls.Add(tbName); gbEdit.Controls.Add(tbUnit); gbEdit.Controls.Add(tbTariff); gbEdit.Controls.Add(cbCalcType);

            btnSave = new Button() { Text = "💾 Сохранить", Location = new Point(590, 25), Size = new Size(190, 35), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0; btnSave.Click += btnSave_Click;
            btnCancel = new Button() { Text = "❌ Отмена", Location = new Point(590, 68), Size = new Size(190, 35), BackColor = Color.FromArgb(149, 165, 166), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCancel.FlatAppearance.BorderSize = 0; btnCancel.Click += btnCancel_Click;
            btnDelete = new Button() { Text = "🗑️ Удалить", Location = new Point(590, 111), Size = new Size(190, 35), BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnDelete.FlatAppearance.BorderSize = 0; btnDelete.Click += btnDelete_Click;
            gbEdit.Controls.Add(btnSave); gbEdit.Controls.Add(btnCancel); gbEdit.Controls.Add(btnDelete);

            btnAdd = new Button() { Text = "➕ Добавить новую услугу", Location = new Point(15, 465), Size = new Size(250, 45), BackColor = Color.FromArgb(46, 204, 113), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAdd.FlatAppearance.BorderSize = 0; btnAdd.Click += btnAdd_Click;
            btnEdit = new Button() { Text = "✏️ Редактировать услугу", Location = new Point(280, 465), Size = new Size(250, 45), BackColor = Color.FromArgb(52, 152, 219), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnEdit.FlatAppearance.BorderSize = 0; btnEdit.Click += btnEdit_Click;
            btnImport = new Button() { Text = "📥 Импорт из CSV", Location = new Point(545, 465), Size = new Size(135, 45), BackColor = Color.FromArgb(241, 196, 15), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnImport.FlatAppearance.BorderSize = 0; btnImport.Click += btnImport_Click;
            btnExport = new Button() { Text = "📤 Экспорт", Location = new Point(690, 465), Size = new Size(130, 45), BackColor = Color.FromArgb(39, 174, 96), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnExport.FlatAppearance.BorderSize = 0; btnExport.Click += btnExport_Click;

            Controls.Add(dgv); Controls.Add(gbEdit);
            Controls.Add(btnAdd); Controls.Add(btnEdit); Controls.Add(btnImport); Controls.Add(btnExport);
            Load += ServicesForm_Load;
        }
    }
}