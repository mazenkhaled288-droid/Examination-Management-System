namespace Examination_Management_System
{
    public class ChooseAllQuestion(string Header, string body, int Marks, List<string> options) : Question(Header, body, Marks)
    {
        public override void display()
        {
            base.display();
            for (int i = 0; i < options.Count; i++)
            {
                Console.WriteLine($"{i + 1} {options[i]}");
            }
        }
    }
}
