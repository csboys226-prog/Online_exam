using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Online_exam.Models;

namespace Online_exam.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public List<Question> ExamQuestions { get; set; } = new();

        public int Score { get; set; } = -1; // -1 means exam not yet submitted

        public void OnGet()
        {
            LoadQuestions();
        }

        public void OnPost()
        {
            Score = 0;
            // Static answer key for demo
            var answers = new List<string> { "C#", "Web Browser", "Model View Controller" };

            for (int i = 0; i < ExamQuestions.Count; i++)
            {
                if (ExamQuestions[i].UserSelectedOption == answers[i])
                {
                    Score++;
                }
            }
        }

        private void LoadQuestions()
        {
            ExamQuestions = new List<Question>
            {
                new Question { Id = 1, Text = "What language is used for ASP.NET?", Options = new List<string>{"Java", "C#", "Python"} },
                new Question { Id = 2, Text = "Where does ASP.NET code run?", Options = new List<string>{"Web Browser", "Database", "Server"} },
                new Question { Id = 3, Text = "What does MVC stand for?", Options = new List<string>{"Model View Controller", "Main Video Core", "Modern View Class"} }
            };
        }
    }
}