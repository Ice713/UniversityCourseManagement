using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityCourseManagement
{
    internal class Course
    {
        private string courseName;
        private string instructor;
        private int credits;

        public Course(string courseName, string instructor, int credits)
        {
            this.courseName = courseName;
            this.instructor = instructor;
            this.credits = credits;
        }

        public string DisplayCourseInfo()
        {
            return $"Course: {courseName} \nInstructor: {instructor} \nCredits: {credits}";
        }
    }
}
