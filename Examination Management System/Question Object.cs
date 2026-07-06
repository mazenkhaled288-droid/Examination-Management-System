namespace Examination_Management_System
{
    public class Question(string Header, string body, int Marks)
    {
        public string Header { get; set; } = Header;
        public string body { get; set; } = body;
        public int Marks { get; set; } = Marks;
        public List<Answer> AnswerList { get; set; } = new List<Answer>();
        public virtual void display()
        {
            Console.WriteLine($" Header: {Header} Body is: {body} Marks is:{Marks} ");
        }
    }
}
