namespace QuizHub.Client
{
    partial class QuizForm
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
            label1 = new Label();
            lblQuestion = new Label();
            lblScore = new Label();
            btnA = new Button();
            btnC = new Button();
            btnD = new Button();
            btnB = new Button();
            lblFeedback = new Label();
            btnNext = new Button();
            btnRestart = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.WhiteSmoke;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(91, 27);
            label1.TabIndex = 0;
            label1.Text = "QuizHub";
            // 
            // lblQuestion
            // 
            lblQuestion.BackColor = Color.White;
            lblQuestion.BorderStyle = BorderStyle.Fixed3D;
            lblQuestion.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblQuestion.Location = new Point(12, 56);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(1074, 109);
            lblQuestion.TabIndex = 1;
            lblQuestion.Text = "Nội dung câu hỏi ";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblScore.Location = new Point(959, 12);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(79, 25);
            lblScore.TabIndex = 2;
            lblScore.Text = "Điểm: 0";
            // 
            // btnA
            // 
            btnA.Location = new Point(29, 192);
            btnA.Name = "btnA";
            btnA.Size = new Size(393, 104);
            btnA.TabIndex = 3;
            btnA.Text = "A";
            btnA.UseVisualStyleBackColor = true;
            // 
            // btnC
            // 
            btnC.Location = new Point(666, 192);
            btnC.Name = "btnC";
            btnC.Size = new Size(393, 104);
            btnC.TabIndex = 4;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            // 
            // btnD
            // 
            btnD.Location = new Point(666, 309);
            btnD.Name = "btnD";
            btnD.Size = new Size(393, 104);
            btnD.TabIndex = 6;
            btnD.Text = "D";
            btnD.UseVisualStyleBackColor = true;
            // 
            // btnB
            // 
            btnB.Location = new Point(29, 317);
            btnB.Name = "btnB";
            btnB.Size = new Size(393, 104);
            btnB.TabIndex = 5;
            btnB.Text = "B";
            btnB.UseVisualStyleBackColor = true;
            // 
            // lblFeedback
            // 
            lblFeedback.BackColor = Color.White;
            lblFeedback.Location = new Point(29, 433);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(1030, 28);
            lblFeedback.TabIndex = 7;
            lblFeedback.Text = "Hãy chọn đáp án";
            lblFeedback.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(29, 474);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(1020, 45);
            btnNext.TabIndex = 8;
            btnNext.Text = "Câu tiếp theo";
            btnNext.UseVisualStyleBackColor = true;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(462, 317);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(159, 75);
            btnRestart.TabIndex = 9;
            btnRestart.Text = "Làm lại ";
            btnRestart.UseVisualStyleBackColor = true;
            // 
            // QuizForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            BackgroundImage = Properties.Resources.Screenshot_2025_11_06_182339;
            ClientSize = new Size(1098, 550);
            Controls.Add(btnRestart);
            Controls.Add(btnNext);
            Controls.Add(lblFeedback);
            Controls.Add(btnD);
            Controls.Add(btnB);
            Controls.Add(btnC);
            Controls.Add(btnA);
            Controls.Add(lblScore);
            Controls.Add(lblQuestion);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Margin = new Padding(4);
            Name = "QuizForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizHub-Offline Quiz ";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblQuestion;
        private Label lblScore;
        private Button btnA;
        private Button btnC;
        private Button btnD;
        private Button btnB;
        private Label lblFeedback;
        private Button btnNext;
        private Button btnRestart;
    }
}
