namespace SchoolAdministration
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person("Danny", "Veugelen", 43),
                new Student("Klaas", "Klaassen", 22, "S54321", "Bedrijfskunde"),
                new Teacher("Bart", "Voet", 50, "T09876", "Programmeren basis")
            };

            foreach (Person p in people)
            {
                Console.WriteLine(p.Describe());
            }
        }

    }
}
