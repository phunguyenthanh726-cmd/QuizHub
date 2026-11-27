using System;
using System.Collections.Generic;
using System.Text;

namespace QuizHub.Shared
{
    public class Question
    {
       //Mã định danh câu hỏi 
       public int Id { get; set; }

        //Nội dung câu hỏi 
        public string Text { get; set; } = "";

        //Danh sách các phương án trả lời 
        public string[] Options {  get; set; } 
            = Array.Empty<string>();


        //Chỉ số của đáp án đúng 
        public int CorrectIndex { get; set; }
    }
}
