using QuizHub.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace QuizHub.Client
{
    public static  class QuestionStore
    {
        public static void Save(string path,List<Question> questions)
        {
            var option= new JsonSerializerOptions { WriteIndented = true  };
            var json_questions = JsonSerializer.Serialize(questions, option);
            var encoding_json_questions= Encoding.UTF8.GetBytes(json_questions);
            using (FileStream fs = new FileStream(
                path,
                FileMode.Create,
                FileAccess.Write))
            {
                fs.Write(encoding_json_questions,0, encoding_json_questions.Length);
            }
        }
        private static byte[] ReadBytes(string path)
        {
            byte[] outputByte;
            using (var fs = new FileStream(
                path,
                FileMode.Open,
                FileAccess.Read))
            {
                var buffer = new byte[1024];
                var totalByte=0;
                var count = 0;
                using (var mem = new MemoryStream())
                {
                    while(true)
                    {
                        var readByte=fs.Read(buffer, 0, buffer.Length);
                        if (readByte == 0) break;
                        count++;
                        totalByte+=readByte;
                        mem.Write(buffer,0, readByte);
                    }
                    outputByte = mem.ToArray();
                }
            }
            return outputByte;
        }
        public static List<Question> Load(string path)
        {
            var bytes = ReadBytes(path);
            var json = Encoding.UTF8.GetString(bytes);
            var output_question = JsonSerializer.Deserialize<List<Question>>(json);
            return output_question?? new List<Question>();
        } 
        public static void Initialize(string path,List<Question> defaultQuestions)
        {
            bool exists= File.Exists(path);
            if (!exists)
                Save(path, defaultQuestions);
            else
                return;
        }
        public static bool IsValidQuestion(Question? question)
        {
            if (question == null) return false;
            if (string.IsNullOrWhiteSpace(question.Text)) return false;
            if (question.Options == null||
                question.Options.Count() != 4 ||
                question.Options.Count() == 0 ) return false;
            if (question.CorrectIndex < 0 || question.CorrectIndex > 3) return false;
            return true;

        }
    }

}
