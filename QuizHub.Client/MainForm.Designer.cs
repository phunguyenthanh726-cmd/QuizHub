namespace QuizHub.Client
{
    partial class MainForm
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
            label2 = new Label();
            btnStartQuiz = new Button();
            btnManageQuestion = new Button();
            btnExit = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Showcard Gothic", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.GradientInactiveCaption;
            label1.Location = new Point(463, 9);
            label1.Name = "label1";
            label1.Size = new Size(176, 45);
            label1.TabIndex = 0;
            label1.Text = "QUIZHUB";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Snap ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(443, 65);
            label2.Name = "label2";
            label2.Size = new Size(216, 23);
            label2.TabIndex = 1;
            label2.Text = "Create · Play · Learn";
            // 
            // btnStartQuiz
            // 
            btnStartQuiz.BackColor = Color.BlanchedAlmond;
            btnStartQuiz.Font = new Font("Snap ITC", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStartQuiz.ForeColor = Color.Goldenrod;
            btnStartQuiz.Location = new Point(158, 113);
            btnStartQuiz.Name = "btnStartQuiz";
            btnStartQuiz.Size = new Size(783, 85);
            btnStartQuiz.TabIndex = 2;
            btnStartQuiz.Text = "Bắt đầu quiz";
            btnStartQuiz.UseVisualStyleBackColor = false;
            btnStartQuiz.Click += btnStartQuiz_Click;
            // 
            // btnManageQuestion
            // 
            btnManageQuestion.BackColor = Color.BlanchedAlmond;
            btnManageQuestion.Font = new Font("Snap ITC", 18F);
            btnManageQuestion.ForeColor = Color.Goldenrod;
            btnManageQuestion.Location = new Point(158, 246);
            btnManageQuestion.Name = "btnManageQuestion";
            btnManageQuestion.Size = new Size(783, 85);
            btnManageQuestion.TabIndex = 3;
            btnManageQuestion.Text = "Quản lý câu hỏi";
            btnManageQuestion.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.BlanchedAlmond;
            btnExit.Font = new Font("Snap ITC", 18F);
            btnExit.ForeColor = Color.Goldenrod;
            btnExit.Location = new Point(158, 388);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(783, 85);
            btnExit.TabIndex = 4;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Snap ITC", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.AppWorkspace;
            label3.Location = new Point(480, 499);
            label3.Name = "label3";
            label3.Size = new Size(138, 23);
            label3.TabIndex = 5;
            label3.Text = "QuizHub v0.1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = Properties.Resources.Screenshot_2025_11_06_182339;
            ClientSize = new Size(1099, 545);
            Controls.Add(label3);
            Controls.Add(btnExit);
            Controls.Add(btnManageQuestion);
            Controls.Add(btnStartQuiz);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QuizHub";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button btnStartQuiz;
        private Button btnManageQuestion;
        private Button btnExit;
        private Label label3;
    }
}