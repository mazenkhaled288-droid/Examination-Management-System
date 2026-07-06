
namespace Examination_Management_System
{
    public abstract class Exam : ICloneable
    {
        protected Exam(int time, int numberOfQuestion, subject examSubject)
        {
            Time = time;
            this.numberOfQuestion = numberOfQuestion;
            ExamSubject = examSubject;
        }

        public int Time { get; set; }
        public int numberOfQuestion { get; set; }
        public subject ExamSubject {  get; set; }
        public Dictionary<Question, Answer> QuestionAnswerDictionary { get; set; } = new Dictionary<Question, Answer>();
        public abstract void ShowExam();
        public int CorrectExam(Dictionary<Question, Answer> studentAnswers)
        {
            int totalMarks = 0;

            
            foreach (var item in studentAnswers)
            {
                Question currentQuestion = item.Key;
                Answer studentAnswer = item.Value;

                Answer correctModelAnswer = QuestionAnswerDictionary[currentQuestion];

                if (studentAnswer.Equals(correctModelAnswer))
                {
                    totalMarks += currentQuestion.Marks; 
                }
            }

            return totalMarks; 
        }
        public object clone()
        {
            Exam ClonedExam=(Exam)this.MemberwiseClone();
            ClonedExam.QuestionAnswerDictionary= new Dictionary<Question, Answer>();
            foreach(var item in this .QuestionAnswerDictionary)
            {
                ClonedExam.QuestionAnswerDictionary.Add(item.Key, item.Value);
            }
            return ClonedExam;
        }

        object ICloneable.Clone()
        {
            throw new NotImplementedException();
        }
    }
}
