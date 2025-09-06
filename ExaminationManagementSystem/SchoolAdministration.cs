using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationManagementSystem
{
    internal class SchoolAdministration

    {
        public string Name { get; set; }
        public string Password { get; set; }
        public List<Student> Students;
        public List<Course> Courses;
        public List<Instructor> Instructors;
        public SchoolAdministration(string name, string password)
        {
            Students = new List<Student>();
            Courses = new List<Course>();
            Instructors = new List<Instructor>();
            Name = name;
            Password = password;
        }
        public bool AddStudent(Student student)
        {
            Students.Add(student);
            return true;
        }
        public bool AddCourse(Course course)
        {
            Courses.Add(course);
            return true;
        }
        public bool AddInstructor(Instructor instructor)
        {
            Instructors.Add(instructor);
            return true;
        }
        public Student FindStudent(String name, string password)
        {
            foreach (var student in Students)
            {
                if (student.Name == name && student.Password == password)
                {
                    return student;
                }
            }
            return null;
        }
        public Student FindStudent(int Id)
        {
            foreach (var student in Students)
            {
                if (student.StudentId == Id)
                {
                    return student;
                }
            }
            return null;
        }

        public Course FindCourse(int courseId)
        {
            foreach (var course in Courses)
            {
                if (course.CourseId == courseId)
                {
                    return course;
                }
            }
            return null;
        }
        public Course FindCourse(string Title)
        {
            foreach (var course in Courses)
            {
                if (course.Title == Title)
                {
                    return course;
                }
            }
            return null;
        }
        public Instructor FindInstructor(String name, string password)
        {
            foreach (var instructor in Instructors)
            {
                if (instructor.Name == name && instructor.Password == password)
                {
                    return instructor;
                }
            }
            return null;
        }
        public Instructor FindInstructor(int instructorId)
        {
            foreach (var instructor in Instructors)
            {
                if (instructor.InstructorId == instructorId)
                {
                    return instructor;
                }
            }
            return null;
        }
        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Course course = FindCourse(courseId);
            Student student = FindStudent(studentId);
            if (course != null && student != null && !student.IsEnrolled(course))
            {
                student.Enroll(course);
                return true;
            }
            return false;
        }

    }
}
