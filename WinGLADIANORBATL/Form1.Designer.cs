namespace WinGLADIANORBATL
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlTOP = new Panel();
            gamename = new Label();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            lblstatus2 = new Label();
            textName1 = new TextBox();
            textNAME2 = new TextBox();
            numericHEALTH1 = new NumericUpDown();
            numericATTACK1 = new NumericUpDown();
            numericARMOR1 = new NumericUpDown();
            numericHEALTH2 = new NumericUpDown();
            numericATTACK2 = new NumericUpDown();
            numericARMOR2 = new NumericUpDown();
            progressBarhealth1 = new ProgressBar();
            progressBarhealth2 = new ProgressBar();
            buttonnextround = new Button();
            buttonautofight = new Button();
            buttonrestart = new Button();
            richTextBox1 = new RichTextBox();
            label1 = new Label();
            pnlTOP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericHEALTH1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericATTACK1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericARMOR1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericHEALTH2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericATTACK2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericARMOR2).BeginInit();
            SuspendLayout();
            // 
            // pnlTOP
            // 
            pnlTOP.Controls.Add(gamename);
            pnlTOP.Location = new Point(294, 12);
            pnlTOP.Name = "pnlTOP";
            pnlTOP.Size = new Size(200, 39);
            pnlTOP.TabIndex = 0;
            // 
            // gamename
            // 
            gamename.Location = new Point(3, 10);
            gamename.Name = "gamename";
            gamename.Size = new Size(150, 20);
            gamename.TabIndex = 0;
            gamename.Text = "ГЛАДИАТОРЫ";
            gamename.TextAlign = ContentAlignment.TopCenter;
            gamename.UseCompatibleTextRendering = true;
            gamename.Click += gamename_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(594, 72);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(194, 260);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 72);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(194, 260);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblstatus2
            // 
            lblstatus2.AutoSize = true;
            lblstatus2.Location = new Point(700, 386);
            lblstatus2.Name = "lblstatus2";
            lblstatus2.Size = new Size(73, 15);
            lblstatus2.TabIndex = 4;
            lblstatus2.Text = "Гладиатор 2";
            // 
            // textName1
            // 
            textName1.Location = new Point(15, 43);
            textName1.Name = "textName1";
            textName1.Size = new Size(169, 23);
            textName1.TabIndex = 5;
            textName1.Text = "МЕЛ БУРМАЛДА";
            textName1.TextAlign = HorizontalAlignment.Center;
            // 
            // textNAME2
            // 
            textNAME2.Location = new Point(688, 43);
            textNAME2.Name = "textNAME2";
            textNAME2.Size = new Size(100, 23);
            textNAME2.TabIndex = 6;
            textNAME2.Text = "ИПЕРАТОГР П.";
            // 
            // numericHEALTH1
            // 
            numericHEALTH1.Location = new Point(227, 72);
            numericHEALTH1.Name = "numericHEALTH1";
            numericHEALTH1.Size = new Size(120, 23);
            numericHEALTH1.TabIndex = 7;
            // 
            // numericATTACK1
            // 
            numericATTACK1.Location = new Point(227, 115);
            numericATTACK1.Name = "numericATTACK1";
            numericATTACK1.Size = new Size(120, 23);
            numericATTACK1.TabIndex = 8;
            // 
            // numericARMOR1
            // 
            numericARMOR1.Location = new Point(227, 161);
            numericARMOR1.Name = "numericARMOR1";
            numericARMOR1.Size = new Size(120, 23);
            numericARMOR1.TabIndex = 9;
            // 
            // numericHEALTH2
            // 
            numericHEALTH2.Location = new Point(468, 72);
            numericHEALTH2.Name = "numericHEALTH2";
            numericHEALTH2.Size = new Size(120, 23);
            numericHEALTH2.TabIndex = 10;
            // 
            // numericATTACK2
            // 
            numericATTACK2.Location = new Point(468, 115);
            numericATTACK2.Name = "numericATTACK2";
            numericATTACK2.Size = new Size(120, 23);
            numericATTACK2.TabIndex = 11;
            // 
            // numericARMOR2
            // 
            numericARMOR2.Location = new Point(468, 161);
            numericARMOR2.Name = "numericARMOR2";
            numericARMOR2.Size = new Size(120, 23);
            numericARMOR2.TabIndex = 12;
            // 
            // progressBarhealth1
            // 
            progressBarhealth1.Location = new Point(101, 380);
            progressBarhealth1.Name = "progressBarhealth1";
            progressBarhealth1.Size = new Size(93, 23);
            progressBarhealth1.TabIndex = 13;
            // 
            // progressBarhealth2
            // 
            progressBarhealth2.Location = new Point(594, 380);
            progressBarhealth2.Name = "progressBarhealth2";
            progressBarhealth2.Size = new Size(100, 23);
            progressBarhealth2.TabIndex = 14;
            // 
            // buttonnextround
            // 
            buttonnextround.Location = new Point(137, 415);
            buttonnextround.Name = "buttonnextround";
            buttonnextround.Size = new Size(75, 23);
            buttonnextround.TabIndex = 15;
            buttonnextround.Text = "УДАР!";
            buttonnextround.UseVisualStyleBackColor = true;
            buttonnextround.Click += button1_Click;
            // 
            // buttonautofight
            // 
            buttonautofight.Location = new Point(359, 415);
            buttonautofight.Name = "buttonautofight";
            buttonautofight.Size = new Size(75, 23);
            buttonautofight.TabIndex = 16;
            buttonautofight.Text = "БОЙ!";
            buttonautofight.UseVisualStyleBackColor = true;
            buttonautofight.Click += buttonautofight_Click;
            // 
            // buttonrestart
            // 
            buttonrestart.Location = new Point(588, 415);
            buttonrestart.Name = "buttonrestart";
            buttonrestart.Size = new Size(129, 23);
            buttonrestart.TabIndex = 17;
            buttonrestart.Text = "ПЕРЕЗАПУСК!";
            buttonrestart.UseVisualStyleBackColor = true;
            buttonrestart.Click += buttonrestart_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(218, 190);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(364, 213);
            richTextBox1.TabIndex = 18;
            richTextBox1.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 386);
            label1.Name = "label1";
            label1.Size = new Size(73, 15);
            label1.TabIndex = 19;
            label1.Text = "Гладиатор 1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(richTextBox1);
            Controls.Add(buttonrestart);
            Controls.Add(buttonautofight);
            Controls.Add(buttonnextround);
            Controls.Add(progressBarhealth2);
            Controls.Add(progressBarhealth1);
            Controls.Add(numericARMOR2);
            Controls.Add(numericATTACK2);
            Controls.Add(numericHEALTH2);
            Controls.Add(numericARMOR1);
            Controls.Add(numericATTACK1);
            Controls.Add(numericHEALTH1);
            Controls.Add(textNAME2);
            Controls.Add(textName1);
            Controls.Add(lblstatus2);
            Controls.Add(pnlTOP);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            pnlTOP.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericHEALTH1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericATTACK1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericARMOR1).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericHEALTH2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericATTACK2).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericARMOR2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTOP;
        private Label lblstatus2;
        private TextBox textName1;
        private TextBox textNAME2;
        private NumericUpDown numericHEALTH1;
        private NumericUpDown numericATTACK1;
        private NumericUpDown numericARMOR1;
        private NumericUpDown numericHEALTH2;
        private NumericUpDown numericATTACK2;
        private NumericUpDown numericARMOR2;
        private ProgressBar progressBarhealth1;
        private ProgressBar progressBarhealth2;
        private Button buttonnextround;
        private Button buttonautofight;
        private Button buttonrestart;
        private RichTextBox richTextBox1;
        private Label gamename;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label1;
    }
}