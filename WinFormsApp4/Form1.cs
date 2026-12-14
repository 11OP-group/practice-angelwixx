using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace WinFormsApp4 
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            ApplyModernDesign();
        }

        private void ApplyModernDesign()
        {
            this.Text = "Астро-Профиль";
            this.BackColor = Color.FromArgb(24, 24, 32);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            label1.Text = "Текущая дата:";
            label1.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(160, 160, 185);

            label2.Text = DateTime.Today.ToString("dd.MM.yyyy");
            label2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(162, 155, 254);

            label3.Text = "Дата рождения:";
            label3.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(160, 160, 185);

            tabPage1.Text = "Карточки";
            tabPage1.BackColor = Color.FromArgb(30, 30, 42);
            tabPage2.Text = "Гороскоп";
            tabPage2.BackColor = Color.FromArgb(30, 30, 42);

            button1.Text = "Рассчитать";
            button1.BackColor = Color.FromArgb(108, 92, 231);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button1.Cursor = Cursors.Hand;
            button1.Click += button1_Click;

            PictureBox[] boxes = { pictureBox1, pictureBox2, pictureBox3, pictureBox4 };
            foreach (var pb in boxes)
            {
                pb.BackColor = Color.FromArgb(40, 40, 55);
                pb.BorderStyle = BorderStyle.FixedSingle;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime birth = dateTimePicker1.Value;

            // 1. Знак зодиака
            var (signName, signSymbol, element, elementColor) = GetZodiacInfo(birth.Day, birth.Month);
            pictureBox1.Image = DrawCardImage(pictureBox1, "ЗНАК ЗОДИАКА", signSymbol, signName, Color.FromArgb(108, 92, 231));
            // Если загрузишь картинки в Ресурсы, вместо строки выше можно написать:
            // pictureBox1.Image = Properties.Resources.oven;

            // 2. Тотемное животное (по году рождения)
            var (animalName, animalEmoji) = GetChineseAnimal(birth.Year);
            pictureBox2.Image = DrawCardImage(pictureBox2, "ТОТЕМ ГОДА", animalEmoji, animalName, Color.FromArgb(0, 184, 148));

            // 3. Счастливое число (нумерологическое число рождения от 1 до 9)
            int luckyNumber = GetLifePathNumber(birth);
            pictureBox3.Image = DrawCardImage(pictureBox3, "ЧИСЛО СУДЬБЫ", luckyNumber.ToString(), "Твоё число", Color.FromArgb(253, 203, 110));

            // 4. Стихия (четвёртый показатель)
            pictureBox4.Image = DrawCardImage(pictureBox4, "СТИХИЯ", "✦", element, elementColor);                                                        
        }

        // Генератор красивых карточек прямо внутри PictureBox
        private Bitmap DrawCardImage(PictureBox pb, string title, string bigCenterText, string bottomText, Color accentColor)
        {
            Bitmap bmp = new Bitmap(pb.Width, pb.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(38, 38, 52));

                // Цветная полоска сверху карточки
                using (SolidBrush barBrush = new SolidBrush(accentColor))
                {
                    g.FillRectangle(barBrush, 0, 0, pb.Width, 6);
                }

                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

                // Верхний заголовок
                using (Font titleFont = new Font("Segoe UI", 8, FontStyle.Bold))
                using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(160, 160, 185)))
                {
                    g.DrawString(title, titleFont, titleBrush, new RectangleF(0, 12, pb.Width, 20), sf);
                }

                // Крупный символ / число по центру
                using (Font bigFont = new Font("Segoe UI", 26, FontStyle.Bold))
                using (SolidBrush bigBrush = new SolidBrush(accentColor))
                {
                    g.DrawString(bigCenterText, bigFont, bigBrush, new RectangleF(0, 28, pb.Width, pb.Height - 55), sf);
                }

                // Подпись снизу
                using (Font bottomFont = new Font("Segoe UI", 10, FontStyle.Bold))
                using (SolidBrush bottomBrush = new SolidBrush(Color.White))
                {
                    g.DrawString(bottomText, bottomFont, bottomBrush, new RectangleF(0, pb.Height - 32, pb.Width, 25), sf);
                }
            }
            return bmp;
        }

        private (string Name, string Symbol, string Element, Color ElemColor) GetZodiacInfo(int day, int month)
        {
            Color fire = Color.FromArgb(255, 118, 117);
            Color earth = Color.FromArgb(85, 239, 196);
            Color air = Color.FromArgb(116, 185, 255);
            Color water = Color.FromArgb(162, 155, 254);

            switch (month)
            {
                case 1: return (day <= 19) ? ("Козерог", "♑", "Земля", earth) : ("Водолей", "♒", "Воздух", air);
                case 2: return (day <= 18) ? ("Водолей", "♒", "Воздух", air) : ("Рыбы", "♓", "Вода", water);
                case 3: return (day <= 20) ? ("Рыбы", "♓", "Вода", water) : ("Овен", "♈", "Огонь", fire);
                case 4: return (day <= 19) ? ("Овен", "♈", "Огонь", fire) : ("Телец", "♉", "Земля", earth);
                case 5: return (day <= 20) ? ("Телец", "♉", "Земля", earth) : ("Близнецы", "♊", "Воздух", air);
                case 6: return (day <= 20) ? ("Близнецы", "♊", "Воздух", air) : ("Рак", "♋", "Вода", water);
                case 7: return (day <= 22) ? ("Рак", "♋", "Вода", water) : ("Лев", "♌", "Огонь", fire);
                case 8: return (day <= 22) ? ("Лев", "♌", "Огонь", fire) : ("Дева", "♍", "Земля", earth);
                case 9: return (day <= 22) ? ("Дева", "♍", "Земля", earth) : ("Весы", "♎", "Воздух", air);
                case 10: return (day <= 22) ? ("Весы", "♎", "Воздух", air) : ("Скорпион", "♏", "Вода", water);
                case 11: return (day <= 21) ? ("Скорпион", "♏", "Вода", water) : ("Стрелец", "♐", "Огонь", fire);
                case 12: return (day <= 21) ? ("Стрелец", "♐", "Огонь", fire) : ("Козерог", "♑", "Земля", earth);
                default: return ("Овен", "♈", "Огонь", fire);
            }
        }

        private (string Name, string Emoji) GetChineseAnimal(int year)
        {
            (string, string)[] animals = {
                ("Обезьяна", "🐒"), ("Петух", "🐓"), ("Собака", "🐕"), ("Свинья", "🐖"),
                ("Крыса", "🐀"), ("Бык", "🐂"), ("Тигр", "🐅"), ("Кролик", "🐇"),
                ("Дракон", "🐉"), ("Змея", "🐍"), ("Лошадь", "🐎"), ("Коза", "🐐")
            };
            return animals[year % 12];
        }

        private int GetLifePathNumber(DateTime date)
        {
            int sum = date.Day + date.Month + date.Year;
            while (sum > 9)
            {
                int temp = 0;
                while (sum > 0)
                {
                    temp += sum % 10;
                    sum /= 10;
                }
                sum = temp;
            }
            return sum;
        }
    }
}