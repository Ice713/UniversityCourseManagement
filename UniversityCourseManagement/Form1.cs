using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UniversityCourseManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDisplay_Click(object sender, EventArgs e)
        {
            Course course = new Course(textBoxCourse.Text, textBoxInstructor.Text, Convert.ToInt32(textBoxCredits.Text));

            MessageBox.Show(course.DisplayCourseInfo());
        }
    }
}
