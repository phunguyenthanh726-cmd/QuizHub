using QuizHub.Shared;
using System.Text.Json;
namespace QuizHub.Client
{
    public partial class QuizForm : Form
    {
        public QuizForm()
        {
            InitializeComponent();

            try
            {
            QuestionStore.Initialize(questionFilePath, CreateSampleQuestion());
            questions = QuestionStore.Load(questionFilePath);

            }
            catch(JsonException ex)
            {
                MessageBox.Show("Lỗi định dạng" + ex.Message);
                questions=CreateSampleQuestion();
            }
            catch(IOException ex)
            {
                MessageBox.Show("Lỗi nhập xuất " + ex.Message);
                questions = CreateSampleQuestion();
            }
            catch(UnauthorizedAccessException ex)
            {
                MessageBox.Show("Lỗi quyền truy cập " + ex.Message);
                questions=CreateSampleQuestion();
            }

            List<Question> validQuestion = new List<Question>();
            var num_validQuestion = 0;
            foreach (var question in questions)
            {
                if (QuestionStore.IsValidQuestion(question))
                {
                    validQuestion.Add(question);
                }
                else
                {
                    num_validQuestion++;
                }
            }
            if(num_validQuestion>0)
                MessageBox.Show($"Đã bỏ qua {num_validQuestion} câu hỏi không hợp lệ!");
            questions=validQuestion;
            if (questions.Count==0 )
            {
                MessageBox.Show("Ngân hàng câu hỏi đang trống!");
                questions = CreateSampleQuestion();
            }
 
            answerButtons = new[]
            {
                btnA, btnB, btnC, btnD
            };

            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].Tag = i;
                answerButtons[i].Click += AnswerButton_Click;
            }

            btnNext.Click += BtnNext_Click;
            btnRestart.Click += BtnRestart_Click;
            ShowQuestion();
        }

        private List<Question> questions;
        private int currentIndex = 0;
        private int score = 0;
        private bool answered = false;
        private Button[] answerButtons;
        private readonly string questionFilePath =
            Path.Combine(AppContext.BaseDirectory, "questions.json");

        private List<Question> CreateSampleQuestion()
        {
            return new List<Question>
            {
                new Question
                {
                    Id = 1,
                    Text = "Một byte gồm bao nhiêu bit?",
                    Options = new[] { "4 bit", "8 bit", "16 bit", "32 bit" },
                    CorrectIndex = 1
                },

                new Question
                {
                    Id = 2,
                    Text = "Giao thức nào cung cấp luồng byte tin cậy?",
                    Options = new[] { "UDP", "TCP", "IP", "ICMP" },
                    CorrectIndex = 1
                }
            };
        }

        private void ShowQuestion()
        {
            Question question = questions[currentIndex];
            lblQuestion.Text = question.Text;
            lblScore.Text = $"Điểm: {score}";
            lblFeedback.Text = "";

            answered = false;

            btnNext.Enabled = false;

            for (int i = 0; i < answerButtons.Length; i++)
            {
                answerButtons[i].Text = question.Options[i];
                answerButtons[i].Enabled = true;
            }
            btnRestart.Enabled = false;
        }
        private void AnswerButton_Click(object? sender, EventArgs e)
        {
            if (answered)
                return;
            if (sender is not Button button)
                return;
            if (button.Tag is not int selectedIndex)
                return;
            answered = true;
            Question question = questions[currentIndex];
            if (selectedIndex == question.CorrectIndex)
            {
                score += 100;
                lblFeedback.Text = "Chính xác!";
            }
            else
            {
                lblFeedback.Text = "Sai! Đáp án đúng: " +
                    question.Options[question.CorrectIndex];
            }

            lblScore.Text = $"Điểm: {score}";

            foreach (Button item in answerButtons)
            {
                item.Enabled = false;
            }
            btnNext.Enabled = true;
        }
        private void BtnNext_Click(object? sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex >= questions.Count)
            {
                lblQuestion.Text = "Hoàn thành!";
                lblFeedback.Text = $"Tổng điểm: {score}";
                btnNext.Enabled = false;
                btnRestart.Enabled = true;
                return;
            }
            ShowQuestion();
        }
        private void BtnRestart_Click(object? sender, EventArgs e)
        {
            currentIndex = 0;
            score = 0;
            ShowQuestion();
        }
    }
}
