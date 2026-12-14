using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinGLADIANORBATL
{
    public partial class Form1 : Form
    {
        private string name1, name2;
        private double health1, health2;
        private double maxHealth1, maxHealth2;
        private double attack1, attack2;
        private double armor1, armor2;
        private double protection1 = 25.0; // защита в % (0..100)
        private double protection2 = 25.0;
        private int blows = 0;
        private bool battleFinished = false;
        private bool battleStarted = false;

        public Form1()
        {
            InitializeComponent();

            // Привязываем кнопки (минус-плюс, чтобы обработчик не подписался дважды)
            buttonnextround.Click -= button1_Click;
            buttonnextround.Click += button1_Click;

            buttonautofight.Click -= buttonautofight_Click;
            buttonautofight.Click += buttonautofight_Click;

            buttonrestart.Click -= buttonrestart_Click;
            buttonrestart.Click += buttonrestart_Click;

            ApplyArenaTheme();
            ConfigureNumericRanges();
            ResetBattle(silent: true);
        }
        // ---------- Вспомогательные методы поиска контролов ----------

        private Control FindCtl(string name)
        {
            Control[] found = Controls.Find(name, true);
            return found.Length > 0 ? found[0] : null;
        }

        private void SetBackColorByName(string name, Color color)
        {
            Control c = FindCtl(name);
            if (c != null) c.BackColor = color;
        }

        private void SetForeColorByName(string name, Color color)
        {
            Control c = FindCtl(name);
            if (c != null) c.ForeColor = color;
        }

        private void SetTextByName(string name, string text)
        {
            Control c = FindCtl(name);
            if (c != null) c.Text = text;
        }
        // ---------- Оформление ----------

        private void ApplyArenaTheme()
        {
            Color bgForm = Color.FromArgb(18, 22, 31);
            Color bgCard = Color.FromArgb(30, 36, 51);
            Color bgInput = Color.FromArgb(46, 55, 76);
            Color bgLog = Color.FromArgb(14, 17, 24);
            Color textPrimary = Color.FromArgb(241, 245, 249);

            this.BackColor = bgForm;
            this.ForeColor = textPrimary;
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.Text = "ГЛАДИАТОР БАТТЛ";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(820, 490);

            // Эти контролы могут отсутствовать в форме - тогда просто пропускаем
            SetBackColorByName("pnlTOP", bgCard);
            SetBackColorByName("pnlLEFT", bgCard);
            SetBackColorByName("pnlRIGHT", bgCard);

            gamename.ForeColor = Color.FromArgb(251, 191, 36);
            gamename.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            SetForeColorByName("lblstatus1", textPrimary);
            SetForeColorByName("lblstatus2", textPrimary);

            StyleTextBox(textName1, bgInput, textPrimary);
            StyleTextBox(textNAME2, bgInput, textPrimary);

            NumericUpDown[] numerics =
            {
                numericHEALTH1, numericATTACK1, numericARMOR1,
                numericHEALTH2, numericATTACK2, numericARMOR2
            };
            foreach (var num in numerics)
            {
                num.BackColor = bgInput;
                num.ForeColor = textPrimary;
                num.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
            richTextBox1.BackColor = bgLog;
            richTextBox1.ForeColor = textPrimary;
            richTextBox1.Font = new Font("Consolas", 9.5F, FontStyle.Regular);
            richTextBox1.ReadOnly = true;
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            StyleButton(buttonnextround, Color.FromArgb(220, 38, 38), Color.White); // УДАР!
            StyleButton(buttonautofight, Color.FromArgb(217, 119, 6), Color.White); // БОЙ!
            StyleButton(buttonrestart, Color.FromArgb(51, 65, 85), textPrimary); // ПЕРЕЗАПУСК!
            ToolTip tip = new ToolTip();
            tip.SetToolTip(numericHEALTH1, "Здоровье гладиатора 1");
            tip.SetToolTip(numericATTACK1, "Атака гладиатора 1");
            tip.SetToolTip(numericARMOR1, "Броня гладиатора 1");
            tip.SetToolTip(numericHEALTH2, "Здоровье гладиатора 2");
            tip.SetToolTip(numericATTACK2, "Атака гладиатора 2");
            tip.SetToolTip(numericARMOR2, "Броня гладиатора 2");
        }

        private void StyleTextBox(TextBox box, Color backColor, Color foreColor)
        {
            box.BackColor = backColor;
            box.ForeColor = foreColor;
            box.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            box.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        private void ConfigureNumericRanges()
        {
            numericHEALTH1.Minimum = 0; numericHEALTH1.Maximum = 9999;
            numericHEALTH2.Minimum = 0; numericHEALTH2.Maximum = 9999;

            numericATTACK1.Minimum = 0; numericATTACK1.Maximum = 999;
            numericATTACK2.Minimum = 0; numericATTACK2.Maximum = 999;

            numericARMOR1.Minimum = 0; numericARMOR1.Maximum = 999;
            numericARMOR2.Minimum = 0; numericARMOR2.Maximum = 999;
        }

        // ---------- Логика боя ----------
        private double ReadStat(NumericUpDown num, double defaultValue)
        {
            if (num.Value <= 0)
                num.Value = (decimal)defaultValue;
            return (double)num.Value;
        }
        private void InitBattleStatsFromControls()
        {
            name1 = string.IsNullOrWhiteSpace(textName1.Text) ? "Гладиатор 1" : textName1.Text.Trim();
            name2 = string.IsNullOrWhiteSpace(textNAME2.Text) ? "Гладиатор 2" : textNAME2.Text.Trim();

            health1 = ReadStat(numericHEALTH1, 100);
            health2 = ReadStat(numericHEALTH2, 100);

            attack1 = ReadStat(numericATTACK1, 22);
            attack2 = ReadStat(numericATTACK2, 20);

            armor1 = ReadStat(numericARMOR1, 40);
            armor2 = ReadStat(numericARMOR2, 35);

            maxHealth1 = health1;
            maxHealth2 = health2;

            blows = 0;
            battleFinished = false;
            battleStarted = true;
        }

        private void ResetBattle(bool silent)
        {
            InitBattleStatsFromControls();
            battleStarted = false;
            richTextBox1.Clear();

            if (!silent)
            {
                AppendLog("Бой перезапущен! Готовность к схватке.", Color.Gold);

            }
            else
            {
                AppendLog("Настройте имена/статы и нажмите «УДАР!» или «БОЙ!».", Color.LightSkyBlue);

            }
            UpdateUI();
        }
        private double CalcDamage(double attack, double armor, double protection)
        {
            if (armor > 0)
            {
                if (attack > armor)
                    return armor - armor * protection / 100.0 + (attack - armor);
                else
                    return attack - attack * protection / 100.0;
            }
            return attack;
        }
        private void DoSingleStrike()
        {
            if (battleFinished)
            {
                MessageBox.Show(
                    "Бой уже завершён! Нажмите «ПЕРЕЗАПУСК!» для нового поединка.",
                    "Гладиатор баттл",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            if (!battleStarted)
            {
                InitBattleStatsFromControls();
                richTextBox1.Clear();
                AppendLog($"АРЕНА ОТКРЫТА: {name1} против {name2}!", Color.Gold);
            }

            if (health1 <= 0 || health2 <= 0)
            {
                FinishBattle();
                return;
            }

            blows++;
            AppendLog($"\n--- Удар #{blows} ---", Color.LightSkyBlue);

            double damage1 = CalcDamage(attack1, armor2, protection2); // урон первого по второму
            double damage2 = CalcDamage(attack2, armor1, protection1); // урон второго по первому

            health1 -= damage2;
            health2 -= damage1;

            // Прочность брони первого
            if (armor1 > 0)
            {
                armor1 -= attack2;
                if (armor1 <= 0)
                {
                    armor1 = 0;
                    AppendLog($"Броня гладиатора {name1} сломана!", Color.Orange);
                }
                else
                {
                    AppendLog($"Броня гладиатора {name1} выдержала!", Color.Silver);
                }
            }

            // Прочность брони второго
            if (armor2 > 0)
            {
                armor2 -= attack1;
                if (armor2 <= 0)
                {
                    armor2 = 0;
                    AppendLog($"Броня гладиатора {name2} сломана!", Color.Orange);
                }
                else
                {
                    AppendLog($"Броня гладиатора {name2} выдержала!", Color.Silver);
                }
            }

            if (health1 < 0) health1 = 0;
            if (health2 < 0) health2 = 0;

            AppendLog($"Урон по {name1}: {damage2:0.##} | Урон по {name2}: {damage1:0.##}", Color.Salmon);
            AppendLog($"Здоровье {name1}: {health1:0.##}, броня: {armor1:0.##}", Color.White);
            AppendLog($"Здоровье {name2}: {health2:0.##}, броня: {armor2:0.##}", Color.White);

            UpdateUI();

            if (health1 <= 0 || health2 <= 0)
            {
                FinishBattle();
            }
        }

        private void FinishBattle()
        {
            battleFinished = true;
            AppendLog("\n=============== БОЙ ЗАВЕРШЁН ===============", Color.Gold);

            if (health1 <= 0 && health2 <= 0)
            {
                AppendLog("Ничья! Оба гладиатора повержены.", Color.LightGreen);
            }
            else if (health1 <= 0)
            {
                AppendLog($"Победил {name2}!", Color.LightGreen);
            }
            else
            {
                AppendLog($"Победил {name1}!", Color.LightGreen);
            }

            AppendLog($"Всего ударов за бой: {blows}", Color.LightSkyBlue);
        }

        private void UpdateUI()
        {
            SetTextByName("lblstatus1", $"{name1} | HP: {health1:0} | Броня: {armor1:0}");
            SetTextByName("lblstatus2", $"{name2} | HP: {health2:0} | Броня: {armor2:0}");

            int max1 = Math.Max(1, (int)Math.Round(maxHealth1));
            int max2 = Math.Max(1, (int)Math.Round(maxHealth2));

            progressBarhealth1.Maximum = max1;
            progressBarhealth2.Maximum = max2;

            progressBarhealth1.Value = Math.Max(0, Math.Min(max1, (int)Math.Round(health1)));
            progressBarhealth2.Value = Math.Max(0, Math.Min(max2, (int)Math.Round(health2)));
        }


        private void AppendLog(string text, Color color)
        {
            richTextBox1.SelectionStart = richTextBox1.TextLength;
            richTextBox1.SelectionLength = 0;
            richTextBox1.SelectionColor = color;
            richTextBox1.AppendText(text + Environment.NewLine);
            richTextBox1.ScrollToCaret();
        }

        // ---------- Кнопки ----------

        // Кнопка «УДАР!»
        private void button1_Click(object sender, EventArgs e)
        {
            DoSingleStrike();
        }

        // Кнопка «БОЙ!» (автобой до конца)
        private void buttonautofight_Click(object sender, EventArgs e)
        {
            if (battleFinished)
            {
                ResetBattle(silent: false);
            }

            int safetyCounter = 0;
            while (!battleFinished && safetyCounter < 1000)
            {
                DoSingleStrike();
                safetyCounter++;
            }
        }

        // Кнопка «ПЕРЕЗАПУСК!»
        private void buttonrestart_Click(object sender, EventArgs e)
        {
            ResetBattle(silent: false);
        }

        // Оставлено для совместимости с событием из Form1.Designer.cs
        private void gamename_Click(object sender, EventArgs e)
        {
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Вы действительно хотите выйти из программы?", "Подтверждение выхода", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) 
            {
                e.Cancel = true;
            }
        }
    }
}




