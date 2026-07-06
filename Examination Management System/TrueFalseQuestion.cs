namespace Examination_Management_System
{
    public class TrueFalseQuestion ( string Header, string body, int Marks ):Question(Header, body, Marks) 
    {
        public override void display()
        {
            base.display();
            Console.WriteLine("True");
            Console.WriteLine("False");
        }
    }
}
