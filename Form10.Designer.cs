using System.Drawing;
using System.Windows.Forms;

namespace AIS_ZhilKomUchet
{
    partial class HelpForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "📖 Справка — Как пользоваться программой";
            this.Size = new Size(750, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "📖 Как пользоваться программой";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(52, 73, 94);
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;

            // TabControl
            TabControl tc = new TabControl();
            tc.Location = new Point(20, 55);
            tc.Size = new Size(700, 410);
            tc.Font = new Font("Arial", 10);

            // Вкладка 1: Общая информация
            TabPage t1 = new TabPage("Общая информация");
            t1.BackColor = Color.White;
            TextBox tb1 = new TextBox();
            tb1.Multiline = true; tb1.ReadOnly = true; tb1.ScrollBars = ScrollBars.Vertical;
            tb1.Font = new Font("Arial", 10); tb1.Dock = DockStyle.Fill; tb1.BorderStyle = BorderStyle.None; tb1.BackColor = Color.White;
            tb1.Text = @"АИС «ЖилКомУчет» - система для автоматизации 
расчета квартирной платы в жилищном кооперативе.

ПОРЯДОК РАБОТЫ:
1. Заполните справочники в правильном порядке
2. Выполните расчет квартплаты за месяц
3. Отмечайте оплату по мере поступления
4. Формируйте отчеты

ГОРЯЧИЕ КЛАВИШИ:
Ctrl+S - сохранить изменения
Ctrl+E - редактировать запись
Esc - отменить / закрыть

НАСТРОЙКИ:
⚙️ В разделе «Настройки» можно сменить пароль.";
            t1.Controls.Add(tb1);

            // Вкладка 2: Справочники
            TabPage t2 = new TabPage("Справочники");
            t2.BackColor = Color.White;
            TextBox tb2 = new TextBox();
            tb2.Multiline = true; tb2.ReadOnly = true; tb2.ScrollBars = ScrollBars.Vertical;
            tb2.Font = new Font("Arial", 10); tb2.Dock = DockStyle.Fill; tb2.BorderStyle = BorderStyle.None; tb2.BackColor = Color.White;
            tb2.Text = @"🎫 ЛЬГОТЫ - категории льгот со скидкой в %
👥 ЖИЛЬЦЫ - ФИО, паспорт, телефон, льгота
🏢 КВАРТИРЫ - адрес, площадь, владелец, лицевой счёт
🔧 УСЛУГИ - наименование, тариф, тип расчета

ТИПЫ РАСЧЕТА УСЛУГ:
• per_area - зависит от площади квартиры
• per_person - зависит от количества жильцов
• per_apartment - фиксированная сумма";
            t2.Controls.Add(tb2);

            // Вкладка 3: Расчет и отчеты
            TabPage t3 = new TabPage("Расчет и отчеты");
            t3.BackColor = Color.White;
            TextBox tb3 = new TextBox();
            tb3.Multiline = true; tb3.ReadOnly = true; tb3.ScrollBars = ScrollBars.Vertical;
            tb3.Font = new Font("Arial", 10); tb3.Dock = DockStyle.Fill; tb3.BorderStyle = BorderStyle.None; tb3.BackColor = Color.White;
            tb3.Text = @"💰 РАСЧЕТ КВАРТПЛАТЫ:
1. Выберите месяц и год
2. Нажмите «Рассчитать»
3. Начисления созданы автоматически
4. Для оплаты выберите строку → «Оплатить»

🖨️ ПЕЧАТЬ КВИТАНЦИИ:
Выберите строку → «Квитанция»

📊 ОТЧЕТЫ:
• Ведомость за месяц - итоги по услугам
• Список должников - квартиры с долгами
• Список льготников - жильцы со скидками

📥 ЭКСПОРТ:
Кнопка «Экспорт в Excel» сохраняет данные в CSV";
            t3.Controls.Add(tb3);

            // Вкладка 4: Советы
            TabPage t4 = new TabPage("Советы");
            t4.BackColor = Color.White;
            TextBox tb4 = new TextBox();
            tb4.Multiline = true; tb4.ReadOnly = true; tb4.ScrollBars = ScrollBars.Vertical;
            tb4.Font = new Font("Arial", 10); tb4.Dock = DockStyle.Fill; tb4.BorderStyle = BorderStyle.None; tb4.BackColor = Color.White;
            tb4.Text = @"💡 ПОЛЕЗНЫЕ СОВЕТЫ:

1. Соблюдайте порядок заполнения справочников:
   Льготы → Жильцы → Квартиры → Услуги

2. Если у жильца нет отчества - оставьте поле пустым

3. При изменении тарифов выполните пересчет за месяц

4. Оплаченные начисления не удаляются при пересчете

5. Кнопка «🏠 Главная» возвращает на начальный экран

6. Текущее время отображается в нижней панели

7. Лицевой счёт можно указать для каждой квартиры";
            t4.Controls.Add(tb4);

            tc.TabPages.Add(t1);
            tc.TabPages.Add(t2);
            tc.TabPages.Add(t3);
            tc.TabPages.Add(t4);

            // Кнопка закрытия
            Button btnClose = new Button();
            btnClose.Text = "Закрыть";
            btnClose.Location = new Point(300, 475);
            btnClose.Size = new Size(150, 35);
            btnClose.BackColor = Color.FromArgb(52, 73, 94);
            btnClose.ForeColor = Color.White;
            btnClose.Font = new Font("Arial", 11, FontStyle.Bold);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(tc);
            this.Controls.Add(btnClose);
        }
    }
}