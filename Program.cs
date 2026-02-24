namespace ImmutableID
{
    class Student
    {
        // auto-implemented properties
        public int Id { get; init; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // default constructor
        public Student()
        {
            Id = 0;
            FirstName = "";
            LastName = "";
        }
        // parameterized constructor
        public Student(int i, string First, string Last)
        {
            Id = i;
            FirstName = First;
            LastName = Last;
        }
        public Student(int i)
        {
            Id = i;
            FirstName = "";
            LastName = "";
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Student Airon = new Student(1);
            Airon.FirstName = "Airon";
            Airon.LastName = "Herman";

            Student Bill = new Student(2);
            Bill.FirstName = "Bill";
            Bill.LastName = "Bob";

            Console.WriteLine($"ID {Airon.Id} Name: {Airon.FirstName} {Airon.LastName}");
            Console.WriteLine($"ID {Bill.Id} Name: {Bill.FirstName} {Bill.LastName}");
        }
    }
}
