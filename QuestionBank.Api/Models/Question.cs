namespace QuestionBank.Api.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<string> Options { get; set; }
        public string CorrectAnswer { get; set; }
    }
}
