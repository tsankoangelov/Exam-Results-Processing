using System;
using System.Drawing;
using System.Windows.Forms;

namespace F128012Project1_Topic9
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private GroupBox grpStudent = null!;
        private GroupBox grpStream = null!;
        private GroupBox grpResult = null!;
        private GroupBox grpStatistics = null!;

        private Label lblFacultyNumber = null!;
        private Label lblStudentName = null!;
        private Label lblPoints = null!;
        private Label lblAverage = null!;
        private Label lblFailed = null!;
        private Label lblExcellent = null!;
        private Label lblCount = null!;

        private TextBox txtFacultyNumber = null!;
        private TextBox txtStudentName = null!;
        private TextBox txtPoints = null!;

        private RadioButton rbStream1 = null!;
        private RadioButton rbStream2 = null!;
        private CheckBox chkParticipation = null!;
        private CheckBox chkCoursework = null!;

        private Button btnEvaluate = null!;
        private Button btnSummary = null!;
        private ListBox lstResults = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpStudent = new GroupBox();
            grpStream = new GroupBox();
            grpResult = new GroupBox();
            grpStatistics = new GroupBox();

            lblFacultyNumber = new Label();
            lblStudentName = new Label();
            lblPoints = new Label();
            lblAverage = new Label();
            lblFailed = new Label();
            lblExcellent = new Label();
            lblCount = new Label();

            txtFacultyNumber = new TextBox();
            txtStudentName = new TextBox();
            txtPoints = new TextBox();

            rbStream1 = new RadioButton();
            rbStream2 = new RadioButton();
            chkParticipation = new CheckBox();
            chkCoursework = new CheckBox();

            btnEvaluate = new Button();
            btnSummary = new Button();
            lstResults = new ListBox();

            SuspendLayout();
            grpStudent.SuspendLayout();
            grpStream.SuspendLayout();
            grpResult.SuspendLayout();
            grpStatistics.SuspendLayout();

            grpStudent.Text = "Data of the student";
            grpStudent.Location = new Point(20, 20);
            grpStudent.Size = new Size(400, 610);

            lblFacultyNumber.Text = "Faculty number:";
            lblFacultyNumber.Location = new Point(20, 35);
            lblFacultyNumber.AutoSize = true;
            txtFacultyNumber.Location = new Point(20, 62);
            txtFacultyNumber.Size = new Size(355, 30);

            lblStudentName.Text = "Name of the student";
            lblStudentName.Location = new Point(20, 118);
            lblStudentName.AutoSize = true;
            txtStudentName.Location = new Point(20, 145);
            txtStudentName.Size = new Size(355, 30);

            lblPoints.Text = "Points:";
            lblPoints.Location = new Point(20, 201);
            lblPoints.AutoSize = true;
            txtPoints.Location = new Point(20, 228);
            txtPoints.Size = new Size(355, 30);

            grpStream.Text = "Stream";
            grpStream.Location = new Point(20, 280);
            grpStream.Size = new Size(355, 85);

            rbStream1.Text = "Stream1";
            rbStream1.Location = new Point(20, 20);
            rbStream1.AutoSize = true;
            rbStream1.Checked = false;

            rbStream2.Text = "Stream2";
            rbStream2.Location = new Point(20, 52);
            rbStream2.AutoSize = true;
            rbStream2.Checked = false;

            grpStream.Controls.AddRange(new Control[] {
                rbStream1, rbStream2
            });

            chkParticipation.Text = "Participation";
            chkParticipation.Location = new Point(20, 390);
            chkParticipation.AutoSize = true;

            chkCoursework.Text = "Coursework submitted";
            chkCoursework.Location = new Point(20, 430);
            chkCoursework.AutoSize = true;

            btnEvaluate.Text = "Evaluate student";
            btnEvaluate.Location = new Point(20, 500);
            btnEvaluate.Size = new Size(355, 45);
            btnEvaluate.Click += btnEvaluateClick;

            grpStudent.Controls.AddRange(new Control[]
            {
                lblFacultyNumber, txtFacultyNumber,
                lblStudentName, txtStudentName,
                lblPoints, txtPoints,
                grpStream, chkParticipation, chkCoursework,
                btnEvaluate
            });

            grpResult.Text = "Results form the test";
            grpResult.Location = new Point(440, 20);
            grpResult.Size = new Size(620, 415);

            lstResults.Location = new Point(16, 30);
            lstResults.Size = new Size(588, 360);
            lstResults.HorizontalScrollbar = true;
            grpResult.Controls.Add(lstResults);

            grpStatistics.Text = "Summary report";
            grpStatistics.Location = new Point(440, 455);
            grpStatistics.Size = new Size(620, 175);

            btnSummary.Text = "Summary report";
            btnSummary.Location = new Point(18, 35);
            btnSummary.Size = new Size(200, 45);
            btnSummary.Click += btnSummaryClick;

            lblAverage.Text = "Average grade: -";
            lblAverage.Location = new Point(245, 35);
            lblAverage.AutoSize = true;

            lblFailed.Text = "Failed students: -";
            lblFailed.Location = new Point(245, 75);
            lblFailed.AutoSize = true;

            lblExcellent.Text = "Excellent students: -";
            lblExcellent.Location = new Point(245, 115);
            lblExcellent.AutoSize = true;

            lblCount.Text = "Total number of students: 0";
            lblCount.Location = new Point(20, 112);
            lblCount.AutoSize = true;

            grpStatistics.Controls.AddRange(new Control[]
            {
                btnSummary, lblAverage, lblFailed, lblExcellent, lblCount
            });

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 655);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Exam Results Processing";
            AcceptButton = btnEvaluate;

            Controls.AddRange(new Control[]
            {
                grpStudent, grpResult, grpStatistics
            });

            grpStatistics.ResumeLayout(false);
            grpStatistics.PerformLayout();
            grpResult.ResumeLayout(false);
            grpStream.ResumeLayout(false);
            grpStream.PerformLayout();
            grpStudent.ResumeLayout(false);
            grpStudent.PerformLayout();
            ResumeLayout(false);
        }

    }
}
