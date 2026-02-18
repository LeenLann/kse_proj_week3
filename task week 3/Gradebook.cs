namespace task_week_3;

public class Gradebook
{
    private List<Student> _students;

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }
    
    public int GetStudentCount() => _students.Count;

    public Gradebook()
    {
        _students = new List<Student>();
    }
    
    public Student? FindStudentById(string id)
    {
        foreach (var student in _students)
        {
            if (student.StudentId == id) return student;
        }
        return null;
    }

    public Student? GetTopStudent()
    {
        Student? result = null;
        double better = -1; 
        foreach (var student in _students)
        {
            double avarage = student.GetAverageGrade();
            if (avarage > better)
            {
                better = avarage;
                result = student;
            }
        }
        
        return result;
    }
}