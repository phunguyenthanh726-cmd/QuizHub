using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuizHub.Client
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            using (var quizForm = new QuizForm())
            {
                this.Hide();
                quizForm.ShowDialog();
            }
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialog =  MessageBox.Show(
                "Bạn có chắc chắn muốn thoát QuizHub không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question );
            if (dialog == DialogResult.Yes)
            {
                this.Close();
            }
            else
                return;
        }
    }
}
