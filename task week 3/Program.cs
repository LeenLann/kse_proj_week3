namespace task_week_3;

class Program
{
    static void Main(string[] args)
    {
        var gradebook = new Gradebook();
        var alice = new Student("Alice", "S001");
        alice.AddGrade(95);
        alice.AddGrade(88);
        var bob = new Student("Bob", "S002");
        bob.AddGrade(72);
        bob.AddGrade(80);
        gradebook.AddStudent(alice);
        gradebook.AddStudent(bob);
        Console.WriteLine(gradebook.GetStudentCount()); // 2
        var top = gradebook.GetTopStudent();
        Console.WriteLine($"{top.Name}: {top.GetAverageGrade()}");
// Alice: 91.5

    }
}