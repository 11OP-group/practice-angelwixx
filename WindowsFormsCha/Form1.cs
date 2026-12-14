using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsCha
{
    public partial class Form1 : Form
    {
        public Form1() 
        { 
            InitializeComponent(); 
            SetupInterface(); 
            SetupChart(); 
        } 
        // Функции, которые строим
         private static double F1(double x) { return Math.Sin(x); }
         private static double F2(double x) { return 0.5 * x; }  
        // Настройка подписей и значений по умолчанию
        private void SetupInterface() 
        { Text = "График функций"; 
          groupBox1.Text = "Входные данные";
          label1.Text = "Начало x:"; 
          label2.Text = "Конец x:";
          label3.Text = "Шаг:";
          button1.Text = "Построить график"; 
          textBox1.Text = "0"; 
          textBox2.Text = "10"; 
          textBox3.Text = "1"; 
        } 
        // Настройка внешнего вида графика
        private void SetupChart() 
        { ChartArea area = chart1.ChartAreas[0];
          area.Area3DStyle.Enable3D = false;
          area.AxisX.Title = "x"; 
          area.AxisY.Title = "y"; 
          area.AxisX.MajorGrid.LineColor = Color.LightGray; 
          area.AxisY.MajorGrid.LineColor = Color.LightGray;
          area.AxisX.Crossing = 0; area.AxisY.Crossing = 0; 
          
          Series s1 = chart1.Series[0]; 
          s1.ChartType = SeriesChartType.Line; 
          s1.BorderWidth = 3; 
          s1.Color = Color.Blue; 
          s1.Name = "y = 2x + 1"; 
          
          Series s2 = chart1.Series[1]; 
          s2.ChartType = SeriesChartType.Line; 
          s2.BorderWidth = 3; 
          s2.Color = Color.Red; 
          s2.Name = "y = 0,5x"; 
          
          chart1.Legends[0].Docking = Docking.Bottom; 
        } 
        // Чтение числа: принимает и запятую, и точку
        private bool TryReadDouble(TextBox box, string name, out double value) 
        { 
            string text = box.Text.Trim()
              .Replace('.', ','); 
            if (double.TryParse(text, NumberStyles.Float, new CultureInfo("ru-RU"), out value))
                return true; 
            MessageBox.Show("Поле «" + name + "» должно быть числом.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
            box.Focus(); box.SelectAll(); 
            return false; 
        } 
        private void button1_Click(object sender, EventArgs e)
        { 
            double xStart, xEnd, step;
            
            if (!TryReadDouble(textBox1, "Начало x", out xStart)) return; 
            if (!TryReadDouble(textBox2, "Конец x", out xEnd)) return; if (!TryReadDouble(textBox3, "Шаг", out step)) return; 
            
            if (xEnd <= xStart) 
            { MessageBox.Show("Конец x должен быть больше начала x.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
              return; 
            }   
            if (step <= 0) 
            { MessageBox.Show("Шаг должен быть больше нуля.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
              return; 
            } 
            int count = (int)Math.Floor((xEnd - xStart) / step + 1e-9); 
            if (count > 10000) 
            { 
                MessageBox.Show("Слишком много точек. Увеличьте шаг.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                return; 
            } 
            chart1.Series[0].Points.Clear();
            chart1.Series[1].Points.Clear(); 
            listBox1.Items.Clear();
            listBox1.Items.Add("x | y1 | y2"); 
            for (int i = 0; i <= count; i++) 
            { 
                double x = xStart + i * step; 
                double y1 = F1(x); 
                double y2 = F2(x); 
                
                chart1.Series[0].Points.AddXY(x, y1); 
                chart1.Series[1].Points.AddXY(x, y2); 
                
                listBox1.Items.Add( x.ToString("0.##") + " | " + y1.ToString("0.##") + " | " + y2.ToString("0.##")); 
            } 
            chart1.ChartAreas[0].RecalculateAxesScale(); 
        }
    }

}
