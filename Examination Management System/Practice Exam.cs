namespace Examination_Management_System
{
    public class PracticeExam : Exam
    {
        public PracticeExam(int time, int numberOfQuestion, subject ExamSubject) : base(time, numberOfQuestion, ExamSubject)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"--- Start Exam: {ExamSubject.name} ---");
            Console.WriteLine($"Time: {Time}  | Number Of Question: {numberOfQuestion}");
            Console.WriteLine("--------------------------------------------------\n");

            Dictionary<Question, Answer> studentAnswers = new Dictionary<Question, Answer>();

            foreach (var pair in QuestionAnswerDictionary)
            {
                Question currentQuestion = pair.Key;


                Console.WriteLine($"[{currentQuestion.Header}] ({currentQuestion.Marks})");
                Console.WriteLine(currentQuestion.body);

                for (int i = 0; i < currentQuestion.AnswerList.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {currentQuestion.AnswerList[i].AnswerText}");
                }

                Console.Write("اكتب رقم إجابتك: ");
                int userChoice = int.Parse(Console.ReadLine()) - 1;


                Answer selectedAnswer = currentQuestion.AnswerList[userChoice];
                studentAnswers.Add(currentQuestion, selectedAnswer);

                Console.WriteLine("--------------------------------------------------");
            }

            Console.Clear();


            int studentScore = CorrectExam(studentAnswers);
            Console.WriteLine($"Total Marks: {studentScore}\n");

            Console.WriteLine("Revision Answer ");
            foreach (var pair in QuestionAnswerDictionary)
            {
                Question q = pair.Key;
                Answer modelAnswer = pair.Value;
                Answer studentAns = studentAnswers[q];

                Console.WriteLine($"Question{q.body}");
                Console.WriteLine($"Answer: {studentAns.AnswerText}");
                Console.WriteLine($"Correct Answer: {modelAnswer.AnswerText}");

                if (studentAns.Equals(modelAnswer))
                {
                 
                    Console.WriteLine("True Answer ");
                }
                else
                {
                    Console.WriteLine("False Answer ");
                }
                Console.ResetColor();
                Console.WriteLine("-----------------------------------------");
            }
        }
    }
}


