using System.Collections.Generic;

namespace GradeManager;

public class Student
{
    public string Name { get; set; }
    
    public int ID { get; set; }

    public List<double> Grades { get; set; }

    public void AddGrade(double grade)
    {
        Grades.AddRange(grade);
    }
}