using System;
using System.Collections.Generic;

class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public List<Course> Courses { get; set; }

    public Student(int id, string name, int age)
    {
        this.StudentId = id;
        this.Name = name;
        this.Age = age;
        this.Courses = new List<Course>();
    }

    public bool Enroll(Course course)
    {
        for (int i = 0; i < Courses.Count; i++)
        {
            if (Courses[i].CourseId == course.CourseId)
                return false;
        }

        Courses.Add(course);
        return true;
    }

    public string PrintDetails()
    {
        string result = $"ID: {StudentId} | Name: {Name} | Age: {Age}\nCourses: ";

        if (Courses.Count == 0)
            result += "No courses";
        else
        {
            for (int i = 0; i < Courses.Count; i++)
                result += Courses[i].Title + "  ";
        }

        return result;
    }
}

class Instructor
{
    public int InstructorId { get; set; }
    public string Name { get; set; }
    public string Specialization { get; set; }

    public Instructor(int id, string name, string specialization)
    {
        this.InstructorId = id;
        this.Name = name;
        this.Specialization = specialization;
    }

    public string PrintDetails()
    {
        return $"ID: {InstructorId} | Name: {Name} | Specialization: {Specialization}";
    }
}

class Course
{
    public int CourseId { get; set; }
    public string Title { get; set; }
    public Instructor Instructor { get; set; }

    public Course(int id, string title, Instructor instructor)
    {
        this.CourseId = id;
        this.Title = title;
        this.Instructor = instructor;
    }

    public string PrintDetails()
    {
        return $"ID: {CourseId} | Title: {Title} | Instructor: {Instructor.Name}";
    }
}

class StudentManager
{
    public List<Student> Students { get; set; }
    public List<Course> Courses { get; set; }
    public List<Instructor> Instructors { get; set; }

    public StudentManager()
    {
        this.Students = new List<Student>();
        this.Courses = new List<Course>();
        this.Instructors = new List<Instructor>();
    }

    public bool AddStudent(Student student)
    {
        if (FindStudent(student.StudentId) != null) return false;
        Students.Add(student);
        return true;
    }

    public bool AddInstructor(Instructor instructor)
    {
        if (FindInstructor(instructor.InstructorId) != null) return false;
        Instructors.Add(instructor);
        return true;
    }

    public bool AddCourse(Course course)
    {
        if (FindCourse(course.CourseId) != null) return false;
        Courses.Add(course);
        return true;
    }

    public Student FindStudent(int id)
    {
        for (int i = 0; i < Students.Count; i++)
            if (Students[i].StudentId == id) return Students[i];
        return null;
    }

    public Course FindCourse(int id)
    {
        for (int i = 0; i < Courses.Count; i++)
            if (Courses[i].CourseId == id) return Courses[i];
        return null;
    }

    public Instructor FindInstructor(int id)
    {
        for (int i = 0; i < Instructors.Count; i++)
            if (Instructors[i].InstructorId == id) return Instructors[i];
        return null;
    }

    public bool UpdateStudent(int id, string name, int age)
    {
        Student student = FindStudent(id);
        if (student == null) return false;

        student.Name = name;
        student.Age = age;
        return true;
    }

    public bool DeleteStudent(int id)
    {
        Student student = FindStudent(id);
        if (student == null) return false;
        Students.Remove(student);
        return true;
    }

    public bool EnrollStudentInCourse(int studentId, int courseId)
    {
        Student student = FindStudent(studentId);
        Course course = FindCourse(courseId);

        if (student == null || course == null) return false;
        return student.Enroll(course);
    }

    public void ShowStudents()
    {
        if (Students.Count == 0) { Console.WriteLine("No students found."); return; }
        for (int i = 0; i < Students.Count; i++)
            Console.WriteLine(Students[i].PrintDetails());
    }

    public void ShowCourses()
    {
        if (Courses.Count == 0) { Console.WriteLine("No courses found."); return; }
        for (int i = 0; i < Courses.Count; i++)
            Console.WriteLine(Courses[i].PrintDetails());
    }

    public void ShowInstructors()
    {
        if (Instructors.Count == 0) { Console.WriteLine("No instructors found."); return; }
        for (int i = 0; i < Instructors.Count; i++)
            Console.WriteLine(Instructors[i].PrintDetails());
    }

    public Student FindStudentByName(string name)
    {
        for (int i = 0; i < Students.Count; i++)
            if (Students[i].Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return Students[i];
        return null;
    }

    public Course FindCourseByTitle(string title)
    {
        for (int i = 0; i < Courses.Count; i++)
            if (Courses[i].Title.Equals(title, StringComparison.OrdinalIgnoreCase)) return Courses[i];
        return null;
    }

    public bool IsStudentEnrolled(int studentId, int courseId)
    {
        Student student = FindStudent(studentId);
        if (student == null) return false;

        for (int i = 0; i < student.Courses.Count; i++)
            if (student.Courses[i].CourseId == courseId) return true;
        return false;
    }
}

class Program
{
    static int ReadInt(string message)
    {
        int value;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Enter a valid number: ");
        return value;
    }

    static void Main()
    {
        StudentManager manager = new StudentManager();
        int choice;

        do
        {
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Add Instructor");
            Console.WriteLine("3. Add Course");
            Console.WriteLine("4. Enroll Student in Course");
            Console.WriteLine("5. Show All Students");
            Console.WriteLine("6. Show All Courses");
            Console.WriteLine("7. Show All Instructors");
            Console.WriteLine("8. Find Student by ID or Name");
            Console.WriteLine("9. Find Course by ID or Title");
            Console.WriteLine("10. Update Student");
            Console.WriteLine("11. Delete Student");
            Console.WriteLine("12. Check Student Enrollment ");
            Console.WriteLine("13. Get Instructor by Course Title ");
            Console.WriteLine("0. Exit");

            choice = ReadInt("Choose an option: ");

            switch (choice)
            {
                case 1:
                    int studentId = ReadInt("Student ID: ");
                    Console.Write("Student name: ");
                    string studentName = Console.ReadLine();
                    int age = ReadInt("Age: ");
                    Console.WriteLine(manager.AddStudent(new Student(studentId, studentName, age))
                        ? "Student added successfully." : "This student ID already exists.");
                    break;

                case 2:
                    int instructorId = ReadInt("Instructor ID: ");
                    Console.Write("Instructor name: ");
                    string instructorName = Console.ReadLine();
                    Console.Write("Specialization: ");
                    string specialization = Console.ReadLine();
                    Console.WriteLine(manager.AddInstructor(new Instructor(instructorId, instructorName, specialization))
                        ? "Instructor added successfully." : "This instructor ID already exists.");
                    break;

                case 3:
                    int courseId = ReadInt("Course ID: ");
                    Console.Write("Course title: ");
                    string title = Console.ReadLine();
                    int courseInstructorId = ReadInt("Instructor ID: ");
                    Instructor selectedInstructor = manager.FindInstructor(courseInstructorId);
                    if (selectedInstructor == null)
                        Console.WriteLine("Instructor not found. Add the instructor first.");
                    else
                        Console.WriteLine(manager.AddCourse(new Course(courseId, title, selectedInstructor))
                            ? "Course added successfully." : "This course ID already exists.");
                    break;

                case 4:
                    int enrollStudentId = ReadInt("Student ID: ");
                    int enrollCourseId = ReadInt("Course ID: ");
                    Console.WriteLine(manager.EnrollStudentInCourse(enrollStudentId, enrollCourseId)
                        ? "Enrollment completed." : "Invalid IDs or student is already enrolled.");
                    break;

                case 5: manager.ShowStudents(); break;
                case 6: manager.ShowCourses(); break;
                case 7: manager.ShowInstructors(); break;

                case 8:
                    Console.Write("Enter student ID or name: ");
                    string studentSearch = Console.ReadLine();
                    Student foundStudent;
                    if (int.TryParse(studentSearch, out int searchedStudentId))
                        foundStudent = manager.FindStudent(searchedStudentId);
                    else
                        foundStudent = manager.FindStudentByName(studentSearch);

                    Console.WriteLine(foundStudent == null ? "Student not found." : foundStudent.PrintDetails());
                    break;

                case 9:
                    Console.Write("Enter course ID or title: ");
                    string courseSearch = Console.ReadLine();
                    Course foundCourse;
                    if (int.TryParse(courseSearch, out int searchedCourseId))
                        foundCourse = manager.FindCourse(searchedCourseId);
                    else
                        foundCourse = manager.FindCourseByTitle(courseSearch);

                    Console.WriteLine(foundCourse == null ? "Course not found." : foundCourse.PrintDetails());
                    break;

                case 10:
                    int updateId = ReadInt("Student ID to update: ");
                    Console.Write("New name: ");
                    string newName = Console.ReadLine();
                    int newAge = ReadInt("New age: ");
                    Console.WriteLine(manager.UpdateStudent(updateId, newName, newAge)
                        ? "Student updated." : "Student not found.");
                    break;

                case 11:
                    int deleteId = ReadInt("Student ID to delete: ");
                    Console.WriteLine(manager.DeleteStudent(deleteId)
                        ? "Student deleted." : "Student not found.");
                    break;

                case 12:
                    int checkStudentId = ReadInt("Student ID: ");
                    int checkCourseId = ReadInt("Course ID: ");
                    Console.WriteLine(manager.IsStudentEnrolled(checkStudentId, checkCourseId)
                        ? "The student is enrolled in this course."
                        : "The student is not enrolled (or an ID is incorrect).");
                    break;

                case 13:
                    Console.Write("Course title: ");
                    Course course = manager.FindCourseByTitle(Console.ReadLine());
                    Console.WriteLine(course == null
                        ? "Course not found."
                        : "Instructor: " + course.Instructor.Name);
                    break;

                case 0: Console.WriteLine("Goodbye."); break;
                default: Console.WriteLine("Invalid option."); break;
            }

        } while (choice != 0);
    }
}

