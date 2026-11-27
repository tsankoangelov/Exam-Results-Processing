using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace F128012Project1_Topic9
{
    public partial class Form1 : Form
    {
        private sealed class StudentResult
        {
            public string facultyNumber {  get; }
            public string name { get; }
            public int stream { get; }
            public int points { get; }
            public int grade { get; }

            public StudentResult(string facultyNumber, string name, int stream, int points, int grade)
            {
                this.facultyNumber = facultyNumber;
                this.name = name;
                this.stream = stream;
                this.points = points;
                this.grade = grade;
            }
        }
        private readonly List<StudentResult> students = new List<StudentResult>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEvaluateClick(object sender, EventArgs e)
        {
            string facultyNumber = txtFacultyNumber.Text.Trim();
            string studentName = txtStudentName.Text.Trim();

            if (string.IsNullOrEmpty(facultyNumber))
            {
                MessageBox.Show("Enter faculty number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFacultyNumber.Focus();
                return;
            }

            if (!Regex.IsMatch(facultyNumber, @"^[0-9]+$"))
            {
                MessageBox.Show("Faculty Number must contains digits only.", "Invalid Faculty Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtFacultyNumber.Focus();
                return;
            }

            if (string.IsNullOrEmpty(studentName))
            {
                MessageBox.Show("Enter name of the student", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStudentName.Focus();
                return;
            }

            if(!Regex.IsMatch(studentName, @"^\p{L}+(?:[ '-]\p{L}+)*$"))
            {
                MessageBox.Show("Student name must contains letters only.", "Invalid Student Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtStudentName.Focus();
                return;
            }

            if (!int.TryParse(txtPoints.Text.Trim(), out int points) || points < 0 || points > 100)
            {
                MessageBox.Show("Number of points must be a whole number between 0 to 100", "Incorrect points", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPoints.Focus();
                return;
            }

            if (!rbStream1.Checked && !rbStream2.Checked)
            {
                MessageBox.Show("Please select a stream.", "Stream Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            int bonusPoints = CalculateBonusPoints();
            int finalPoints = Math.Min(100, points + bonusPoints);
            int grade = CalculateGrade(finalPoints);
            int stream = rbStream1.Checked ? 1 : 2;

            StudentResult student = new StudentResult(facultyNumber, studentName, stream, finalPoints, grade);

            students.Add(student);

            lstResults.Items.Add(
                $"{student.facultyNumber} | {student.name} |" +
                $"Stream {student.stream} | {student.points} |" +
                $"{GetGradeName(student.grade)} ({student.grade})");

            lblCount.Text = $"Number of students: {students.Count}";
            ClearSummary();
            ClearInputFields();
        }

        private int CalculateBonusPoints()
        {
            int bonus = 0;
            
            if (chkParticipation.Checked)
            {
                bonus += 5;
            }

            if (chkCoursework.Checked)
            {
                bonus += 5;
            }

            return bonus;
        }

        private static int CalculateGrade(int points)
        {
            if (points <= 49)
            {
                return 2;
            }
            else if (points <= 61)
            {
                return 3;
            }
            else if (points <= 74)
            {
                return 4;
            }
            else if (points <= 87)
            {
                return 5;
            }
            else
            {
                return 6;
            }
        }

        private static string GetGradeName(int grade)
        {
            switch(grade)
            {
                case 2:
                    return "Fail";
                case 3:
                    return "Satisfactory";
                case 4:
                    return "Good";
                case 5:
                    return "Very Good";
                case 6:
                    return "Excellent";
                default:
                    return "Invalid Grade";
            }
        }

        private void btnSummaryClick(object sender, EventArgs e)
        {
            if (students.Count == 0)
            {
                MessageBox.Show("There are no students.", "Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int totalGrades = 0;
            int failedCount = 0;
            int excellentCount = 0;

            foreach (StudentResult student in students)
            {
                totalGrades += student.grade;

                if (student.grade == 2)
                {
                    failedCount++;
                }

                if (student.grade == 6)
                {
                    excellentCount++;
                }
            }

            double averageGrade = (double)totalGrades / students.Count;

            lblAverage.Text = $"Average Grade {averageGrade:F2}";
            lblFailed.Text = $"Failed Students: {failedCount}";
            lblExcellent.Text = $"Excellent Students: {excellentCount}";
        }

        private void ClearInputFields()
        {
            txtFacultyNumber.Clear();
            txtStudentName.Clear();
            txtPoints.Clear();
            chkParticipation.Checked = false;
            chkCoursework.Checked = false;
            rbStream1.Checked = false;
            rbStream2.Checked = false;
            txtFacultyNumber.Focus();
        }

        private void ClearSummary()
        {
            lblAverage.Text = "Average Grade: -";
            lblFailed.Text = "Failed Students: -";
            lblExcellent.Text = "Excellent Students: -";
        }
    }
}
