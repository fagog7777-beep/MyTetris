namespace Tetris
{
    partial class Game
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
            components = new System.ComponentModel.Container();
            pictureBox1 = new PictureBox();
            gameTimer = new System.Windows.Forms.Timer(components);
            labelResult = new Label();
            labelRes = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(466, 675);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // gameTimer
            // 
            gameTimer.Enabled = true;
            gameTimer.Interval = 280;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // labelResult
            // 
            labelResult.Location = new Point(484, 161);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(305, 117);
            labelResult.TabIndex = 1;
            labelResult.Text = "Результат";
            labelResult.TextAlign = ContentAlignment.MiddleCenter;
            labelResult.UseWaitCursor = true;
            // 
            // labelRes
            // 
            labelRes.Location = new Point(484, 278);
            labelRes.Name = "labelRes";
            labelRes.Size = new Size(305, 126);
            labelRes.TabIndex = 2;
            labelRes.Text = "0";
            labelRes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 699);
            Controls.Add(labelRes);
            Controls.Add(labelResult);
            Controls.Add(pictureBox1);
            KeyPreview = true;
            Name = "Game";
            Text = "Tetris";
            FormClosed += Game_FormClosed;
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label labelResult;
        private Label labelRes;
        public System.Windows.Forms.Timer gameTimer;
    }
}
