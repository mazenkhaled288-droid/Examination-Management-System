namespace Examination_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            subject math = new subject(101, "Basic Mathematics");

            
            PracticeExam practice = new PracticeExam(30, 2, math);

            
            Question q1 = new Question("Q1", "What is 5 + 5?", 5);
            Answer a1 = new Answer(1, "10");
            Answer a2 = new Answer(2, "20");
            q1.AnswerList.Add(a1);
            q1.AnswerList.Add(a2);

            Question q2 = new Question("Q2", "What is 10 * 2?", 5);
            Answer a3 = new Answer(3, "20");
            Answer a4 = new Answer(4, "30");
            q2.AnswerList.Add(a3);
            q2.AnswerList.Add(a4);

      
            practice.QuestionAnswerDictionary.Add(q1, a1); 
            practice.QuestionAnswerDictionary.Add(q2, a3); 

            
            practice.ShowExam();

            Console.ReadKey();
        }
    }
}
