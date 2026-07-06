namespace Examination_Management_System
{
   public class subject
    {
        public int id { get; set; }
        public string name { get; set; }

        public List<Student> students { get; set; }

        public subject(int id, string name)
        {
            this.id = id;
            this.name = name;
            students = new List<Student>();
        }

        public void addStudent(Student student)
        {
            students.Add(student);
        }

    }
}
