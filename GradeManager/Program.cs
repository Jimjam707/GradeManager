using GradeManager;


List<Student> students = new List<Student>();


Student student1 = new Student { Name = "Jimi Adams", ID = 1001 };
Student student2 = new Student { Name = "Ben Franklin", ID = 1002 };
Student student3 = new Student { Name = "Liam Neeson", ID = 1003 };
Student student4 = new Student { Name = "Jennifer Aniston", ID = 1004 };


students.Add(student1);
students.Add(student2);
students.Add(student3);
students.Add(student4);


student1.AddGrade(94.3);
student1.AddGrade(90.0, 78.9, 95.4);

student2.AddGrade(88.5);
student2.AddGrade(92.1, 85.6, 91.2);

student3.AddGrade(76.8);
student3.AddGrade(82.4, 79.3, 85.1);

student4.AddGrade(95.7);
student4.AddGrade(98.2, 94.5, 96.8);


Console.WriteLine("Student Grade Information:\n");

foreach (var student in students)
{
    Console.WriteLine($"Student ID: {student.ID}");
    Console.WriteLine($"Name: {student.Name}");
    Console.Write("Grades: ");
    
    
    foreach (var grade in student.Grades)
    {
        Console.Write($"{grade:F1} ");
    }
    
    Console.WriteLine(); 
    Console.WriteLine($"Average Grade: {student.CalculateAverageGrade():F2}");
    Console.WriteLine(); 
}