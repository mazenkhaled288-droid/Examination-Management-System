namespace Examination_Management_System
{
    public class Answer
    {
        public Answer(int answerId, string answerText)
        {
            AnswerId = answerId;
            AnswerText = answerText;
        }

        public int AnswerId { get; set; }
        public string AnswerText { get; set; }

        public override bool Equals(object obj)
        {
            if(obj is Answer otherAnswer)
            {
                return this.AnswerId == otherAnswer.AnswerId;
            }
            return false;
        }

    }
}
