using System;
using System.Drawing;
using System.Windows.Forms;

namespace CyberPizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Настройка внешнего вида
            this.Text = "Заказ пиццы";
            this.BackColor = Color.LightSkyBlue;

            groupBox1.Text = "Тип пиццы";
            groupBox2.Text = "Размер пиццы";
            groupBox2.BackColor = Color.PaleGreen;
            groupBox3.Text = "Добавки (20 руб)";
            groupBox3.BackColor = Color.PaleGreen;

            radioButton1.Text = "Маргарита 300 р.";
            radioButton2.Text = "Римская 500 р.";
            radioButton3.Text = "Четыре сыра 700 р.";
            radioButton4.Text = "Мясная 800 р.";
            radioButton5.Text = "Вега 350 р.";
            radioButton1.Checked = true;

            radioButton6.Text = "32 см. (x1.0)";
            radioButton7.Text = "45 см. (x1.5)";
            radioButton8.Text = "55 см. (x1.9)";
            radioButton6.Checked = true;

            checkBox1.Text = "Анчоусы (+20 р.)";
            checkBox2.Text = "Грибы (+20 р.)";
            checkBox3.Text = "Горчица (+20 р.)";
            checkBox4.Text = "Халапеньо (+20 р.)";

            button1.Text = "Рассчитать заказ";
            label1.ForeColor = Color.DarkRed;
            label1.Font = new Font("Arial", 12, FontStyle.Bold);

            // 1. Привязываем клик по кнопке (защита от двойного срабатывания)
            button1.Click -= button1_Click;
            button1.Click += button1_Click;

            // 2. Привязываем пересчёт при выборе любого пункта
            radioButton1.CheckedChanged += Item_Changed;
            radioButton2.CheckedChanged += Item_Changed;
            radioButton3.CheckedChanged += Item_Changed;
            radioButton4.CheckedChanged += Item_Changed;
            radioButton5.CheckedChanged += Item_Changed;
            radioButton6.CheckedChanged += Item_Changed;
            radioButton7.CheckedChanged += Item_Changed;
            radioButton8.CheckedChanged += Item_Changed;

            checkBox1.CheckedChanged += Item_Changed;
            checkBox2.CheckedChanged += Item_Changed;
            checkBox3.CheckedChanged += Item_Changed;
            checkBox4.CheckedChanged += Item_Changed;

            // Считаем начальную сумму сразу при открытии окна
            CalculateSum();
        }

        // Метод расчёта, который обновляет сумму в label1
        private double CalculateSum()
        {
            double summaOrder = 0;

            // Базовая цена пиццы
            if (radioButton1.Checked) { summaOrder += 300; }
            if (radioButton2.Checked) { summaOrder += 500; }
            if (radioButton3.Checked) { summaOrder += 700; }
            if (radioButton4.Checked) { summaOrder += 800; }
            if (radioButton5.Checked) { summaOrder += 350; }

            // Коэффициент за размер
            if (radioButton6.Checked) { summaOrder *= 1.0; }
            if (radioButton7.Checked) { summaOrder *= 1.5; }
            if (radioButton8.Checked) { summaOrder *= 1.9; }

            // Добавки по 20 рублей
            if (checkBox1.Checked) { summaOrder += 20; }
            if (checkBox2.Checked) { summaOrder += 20; }
            if (checkBox3.Checked) { summaOrder += 20; }
            if (checkBox4.Checked) { summaOrder += 20; }

            label1.Text = "Сумма заказа: " + summaOrder.ToString("N2") + " руб.";
            return summaOrder;
        }

        // Срабатывает при клике по любому RadioButton или CheckBox
        private void Item_Changed(object sender, EventArgs e)
        {
            CalculateSum();
        }

        // Срабатывает при нажатии на кнопку "Рассчитать заказ"
        private void button1_Click(object sender, EventArgs e)
        {
            double total = CalculateSum();
            MessageBox.Show("Заказ оформлен!\nИтого к оплате: " + total.ToString("N2") + " руб.", "Пиццерия");
        }

        private void skidka_CheckedChanged(object sender, EventArgs e)
        {
            if(skidka.Checked) { summaOrder *= 0.8; }

        }
    }
}
