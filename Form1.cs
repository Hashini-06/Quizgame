
using System;
using System.Windows.Forms;

namespace Quizgame
{
    public partial class Form1 : Form
    {
        int score = 0;
        bool answered = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (answered)
                return;

            if (radioButton1.Checked ||
                radioButton2.Checked ||
                radioButton3.Checked ||
                radioButton4.Checked)
            {
                answered = true;

                if (radioButton2.Checked)
                {
                    score++;
                    lblScore.Text = "Score: " + score;
                    MessageBox.Show("Correct Answer!");
                }
                else
                {
                    MessageBox.Show("Wrong Answer! The correct answer is New Delhi.");
                }

                btnSubmit.Enabled = false;
            }
            else
            {
                MessageBox.Show("Please select an answer.");
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            lblQuestion.Text = "2. Which language are we using?";
            radioButton1.Text = "Java";
            radioButton2.Text = "Python";
            radioButton3.Text = "C#";
            radioButton4.Text = "C++";

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            btnSubmit.Enabled = true;
            answered = false;

            // The second question's correct answer is C#.
            btnSubmit.Click -= btnSubmit_Click;
            btnSubmit.Click += btnSubmit_Click;
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                score++;

                lblScore.Text = "Score: " + score;

                MessageBox.Show("Correct Answer!");
            }
            else if (radioButton1.Checked ||
                     radioButton3.Checked ||
                     radioButton4.Checked)
            {
                MessageBox.Show("Wrong Answer!");
            }
            else
            {
                MessageBox.Show("Please select an answer!");
            }
        }

        private void btnNext_Click_1(object sender, EventArgs e)
        {

        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Quiz Completed!\n\nYour Final Score: " + score,
                "Final Score"
            );
        
    }
    }
}
