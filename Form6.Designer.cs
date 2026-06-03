using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class CalculationForm
    {
        private DateTimePicker dtpPeriod;
        private Button btnCalculate, btnPay, btnHistory, btnPrint, btnExport;
        private DataGridView dgvCharges;
        private Label lblTotal, lblSearch;
        private TextBox tbSearch;

        private void InitializeComponent()
        {
            this.BackColor = Color.FromArgb(236, 240, 241);
            this.Text = "💰 Расчет квартплаты";
            this.Size = new Size(1050, 580);
            this.StartPosition = FormStartPosition.CenterParent;

            // Период
            dtpPeriod = new DateTimePicker();
            dtpPeriod.Location = new Point(12, 12);
            dtpPeriod.Format = DateTimePickerFormat.Custom;
            dtpPeriod.CustomFormat = "MMMM yyyy";
            dtpPeriod.Size = new Size(150, 22);

            // Кнопки
            btnCalculate = CreateButton("🔄 Рассчитать", 170, Color.FromArgb(46, 204, 113));
            btnCalculate.Click += btnCalculate_Click;

            btnPay = CreateButton("💳 Оплатить", 300, Color.FromArgb(52, 152, 219));
            btnPay.Click += btnPay_Click;

            btnPrint = CreateButton("🖨️ Квитанция", 430, Color.FromArgb(155, 89, 182));
            btnPrint.Click += btnPrint_Click;

            btnHistory = CreateButton("📜 История", 560, Color.FromArgb(241, 196, 15));
            btnHistory.Click += btnHistory_Click;

            btnExport = CreateButton("📥 Экспорт", 690, Color.FromArgb(39, 174, 96));
            btnExport.Click += btnExport_Click;

            // Поиск
            lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.Font = new Font("Arial", 9);
            lblSearch.Location = new Point(830, 15);
            lblSearch.AutoSize = true;

            tbSearch = new TextBox();
            tbSearch.Font = new Font("Arial", 9);
            tbSearch.Location = new Point(870, 12);
            tbSearch.Size = new Size(150, 22);
            tbSearch.TextChanged += tbSearch_TextChanged;

            // Таблица
            dgvCharges = new DataGridView();
            dgvCharges.Location = new Point(12, 50);
            dgvCharges.Size = new Size(1010, 430);

            // Итого
            lblTotal = new Label();
            lblTotal.Text = "ИТОГО: 0.00 руб.";
            lblTotal.Font = new Font("Arial", 11, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(44, 62, 80);
            lblTotal.Location = new Point(12, 490);
            lblTotal.AutoSize = true;

            // Добавляем на форму
            this.Controls.Add(lblSearch);
            this.Controls.Add(tbSearch);
            this.Controls.Add(btnExport);
            this.Controls.Add(btnHistory);
            this.Controls.Add(btnPrint);
            this.Controls.Add(btnPay);
            this.Controls.Add(btnCalculate);
            this.Controls.Add(dtpPeriod);
            this.Controls.Add(dgvCharges);
            this.Controls.Add(lblTotal);
            this.Load += CalculationForm_Load;
        }

        private Button CreateButton(string text, int x, Color color)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new Point(x, 10);
            btn.Size = new Size(120, 28);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Arial", 9, FontStyle.Bold);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }
    }
}