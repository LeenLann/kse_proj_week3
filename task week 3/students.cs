namespace task_week_3;
public class Student
{
    private string _name;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value)) throw new Exception("cannot be empty");
            _name = value;
        }
    }
    
    public string StudentId { get; private set; }

    private List<int> _gradeList;

    public Student(string name, string studentId)
    {
        this.Name = name;
        this.StudentId = studentId;
        this._gradeList = new List<int>();
    }

    public void AddGrade(int grade)
    {
        if (0 > grade || grade > 100) throw new Exception("out range of 0-100");
        _gradeList.Add(grade);
    }

    public double GetAverageGrade() => (_gradeList.Count == 0) ? 0 : _gradeList.Average();

    public int GetGradeCount() => _gradeList.Count;
}