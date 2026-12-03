namespace Tetris
{
    partial class TetrisMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnEasy = new Button();
            btnNormal = new Button();
            btnHard = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(282, 51);
            label1.Name = "label1";
            label1.Size = new Size(240, 102);
            label1.TabIndex = 0;
            label1.Text = "ДОБРО ПОЖАЛОВАТЬ! ВЫБЕРИТЕ УРОВЕНЬ СЛОЖНОСТИ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnEasy
            // 
            btnEasy.Location = new Point(205, 243);
            btnEasy.Name = "btnEasy";
            btnEasy.Size = new Size(91, 54);
            btnEasy.TabIndex = 1;
            btnEasy.Text = "Лёгкий";
            btnEasy.UseVisualStyleBackColor = true;
            btnEasy.Click += btnEasy_Click;
            // 
            // btnNormal
            // 
            btnNormal.Location = new Point(363, 243);
            btnNormal.Name = "btnNormal";
            btnNormal.Size = new Size(91, 54);
            btnNormal.TabIndex = 2;
            btnNormal.Text = "Средний";
            btnNormal.UseVisualStyleBackColor = true;
            btnNormal.Click += btnNormal_Click;
            // 
            // btnHard
            // 
            btnHard.Location = new Point(517, 243);
            btnHard.Name = "btnHard";
            btnHard.Size = new Size(91, 54);
            btnHard.TabIndex = 3;
            btnHard.Text = "Сложный";
            btnHard.UseVisualStyleBackColor = true;
            btnHard.Click += btnHard_Click;
            // 
            // TetrisMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHard);
            Controls.Add(btnNormal);
            Controls.Add(btnEasy);
            Controls.Add(label1);
            Name = "TetrisMenu";
            Text = "Меню";
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button btnEasy;
        private Button btnNormal;
        private Button btnHard;
    }
}