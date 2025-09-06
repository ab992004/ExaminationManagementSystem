namespace ExaminationManagementSystem
{
    internal class Program
    {

        static void Main(string[] args)
        {
            SchoolAdministration Admin = new SchoolAdministration("Abdelrahman", "123");
            Student student;
            Instructor instructor;
            Course course;
            bool flag = true;
            int choice;
            string? name;
            string? password;
            string? specialization;
            int age;
            int StudentId;
            int CourseId;
            int InstructorId;
            StudentExam studentExam;
            Console.WriteLine("First, you need to log in as an admin to add teachers, students, and subjects use( username = Abdelrahman, password = 123)");

            while (true)
            {
                flag = true;
                Console.WriteLine("1:Student\n2:Instructor\n3:Admin");
                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                if (choice == 1)
                {
                    Console.WriteLine("Enter UserName");
                    name = Console.ReadLine();
                    Console.WriteLine("Enter Password");
                    password = Console.ReadLine();
                    student = Admin.FindStudent(name, password);
                    if (student != null)
                    {
                        Console.WriteLine($"Welcome {student.Name}");
                        while (flag)
                        {
                            Console.WriteLine("1:Start Exam\n2:Logout");
                            try
                            {
                                choice = Convert.ToInt32(Console.ReadLine());
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                continue;
                            }
                            switch (choice)
                            {
                                case 1:
                                    foreach (var courseItem in student.Courses)
                                    {
                                        Console.WriteLine(courseItem.PrintDetails());
                                    }
                                    Console.WriteLine("Enter Course ID to start exam:");
                                    CourseId = Convert.ToInt32(Console.ReadLine());
                                    course = Admin.FindCourse(CourseId);
                                    if (course != null && student.IsEnrolled(course))
                                    {
                                        studentExam = new StudentExam(course.Exam, student);
                                        studentExam.TakeExam();
                                    }
                                    else
                                    {
                                        Console.WriteLine("You are not enrolled in this course or invalid course ID.");
                                    }
                                    break;
                                case 2:
                                    flag = false;
                                    break;
                                default:
                                    Console.WriteLine("invalid input");
                                    break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Wrong User name or Password");
                    }
                }
                else if (choice == 2)
                {
                    Console.WriteLine("Enter UserName");
                    name = Console.ReadLine();
                    Console.WriteLine("Enter Password");
                    password = Console.ReadLine();
                    instructor = Admin.FindInstructor(name, password);
                    if (instructor != null)
                    {
                        Console.WriteLine($"Welcome {instructor.Name}");
                        while (flag)
                        {
                            Console.WriteLine("1:Add Exam\n2:Logout");
                            try
                            {
                                choice = Convert.ToInt32(Console.ReadLine());
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                continue;
                            }
                            switch (choice)
                            {
                                case 1:
                                    foreach (var courseItem in instructor.Courses)
                                    {
                                        Console.WriteLine(courseItem.PrintDetails());
                                    }
                                    Console.WriteLine("Enter Course ID to add exam:");
                                    CourseId = Convert.ToInt32(Console.ReadLine());
                                    course = Admin.FindCourse(CourseId);
                                    if (course == null || course.Instructor != instructor)
                                    {
                                        Console.WriteLine("Invalid Course ID or you are not the instructor for this course.");
                                        break;
                                    }
                                    instructor.AddExam(course);
                                    break;
                                case 2:
                                    flag = false;
                                    break;
                                default:
                                    Console.WriteLine("invalid input");
                                    break;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Wrong User name or Password");
                    }
                }
                else if (choice == 3)
                {
                    Console.WriteLine("Enter UserName");
                    name = Console.ReadLine();
                    Console.WriteLine("Enter Password");
                    password = Console.ReadLine();
                    if (name == Admin.Name && password == Admin.Password)
                    {
                        Console.WriteLine($"Welcome {Admin.Name}");
                        while (flag)
                        {
                            Console.WriteLine("1:Add Student\n2:Add Instructor\n3:Add Course\n4:Enroll Student in Course\n5:Logout");
                            try
                            {
                                choice = Convert.ToInt32(Console.ReadLine());
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                                continue;
                            }
                            switch (choice)
                            {
                                case 1:
                                    Console.WriteLine("Enter Student Name:");
                                    name = Console.ReadLine();
                                    Console.WriteLine("Enter Student Age:");
                                    try
                                    {
                                        age = Convert.ToInt32(Console.ReadLine());
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine(ex.Message);
                                        break;
                                    }
                                    Console.WriteLine("Enter Student Password:");
                                    password = Console.ReadLine();
                                    student = new Student(password, name, age);
                                    Admin.AddStudent(student);
                                    break;
                                case 2:
                                    Console.WriteLine("Enter Instructor Name:");
                                    name = Console.ReadLine();
                                    Console.WriteLine("Enter Instructor Specialization:");
                                    specialization = Console.ReadLine();
                                    Console.WriteLine("Enter Instructor Password:");
                                    password = Console.ReadLine();
                                    instructor = new Instructor(password, name, specialization);
                                    Admin.AddInstructor(instructor);
                                    break;
                                case 3:
                                    if (Admin.Instructors.Count == 0)
                                    {
                                        Console.WriteLine("No instructors available. Please add an instructor first.");
                                        break;
                                    }
                                    Console.WriteLine("Enter Course Title:");
                                    string title = Console.ReadLine();
                                    Console.WriteLine("Available Instructors:");
                                    foreach (var instr in Admin.Instructors)
                                    {
                                        Console.WriteLine(instr.PrintDetails());
                                    }
                                    Console.WriteLine("Enter Instructor ID for the course:");
                                    InstructorId = Convert.ToInt32(Console.ReadLine());
                                    instructor = Admin.FindInstructor(InstructorId);

                                    if (instructor == null)
                                    {
                                        Console.WriteLine("Invalid Instructor ID.");
                                        break;
                                    }
                                    course = new Course(instructor, title);
                                    instructor.Courses.Add(course);
                                    Admin.AddCourse(course);
                                    break;
                                case 4:
                                    Console.Write("Enter student ID: ");
                                    StudentId = Convert.ToInt32(Console.ReadLine());
                                    Console.Write("Enter course ID: ");
                                    CourseId = Convert.ToInt32(Console.ReadLine());
                                    if (!Admin.EnrollStudentInCourse(StudentId, CourseId))
                                    {
                                        Console.WriteLine("Can't enrolled, the student may already be enrolled in the course.\n");
                                    }

                                    break;
                                case 5:
                                    flag = false;
                                    break;
                                default:
                                    Console.WriteLine("invalid input");
                                    break;
                            }
                        }
                    }

                    else
                    {
                        Console.WriteLine("Wrong User name or Password");
                    }

                }

            }
        }
    }
}