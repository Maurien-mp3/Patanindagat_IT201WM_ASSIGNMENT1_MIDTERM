using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Patanindagat_IT201WM_ASSIGNMENT1_MIDTERM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double prelimCP = ComputeAverage(new TextBox[] { PT_Ass1txt, PT_Ass2txt, PT_SW1txt, PT_SW2txt, PT_RT1txt, PT_RT2txt });
                double prelimLab = ComputeAverage(new TextBox[] { PT_Lab1txt, PT_Lab2txt, PT_Lab3txt, PT_Lab4txt });
                double prelimQuiz = ComputeAverage(new TextBox[] { PT_Quiz1txt, PT_Quiz2txt, PT_Quiz3txt });
                double prelimLabEx = ComputeAverage(new TextBox[] { PT_Labex1txt, PT_Labex2txt });
                double prelimWritten = ParseScore(PT_Examtxt);

                double prelimGrade = (prelimCP * 0.10) + (prelimLab * 0.10) + (prelimQuiz * 0.20) + (prelimLabEx * 0.20) + (prelimWritten * 0.40);
                txtPrelimResult.Text = prelimGrade.ToString("0.00");

                double midtermCP = ComputeAverage(new TextBox[] { MT_Ass1txt, MT_Ass2txt, MT_SW1txt, MT_SW2txt, MT_RT1txt, MT_RT2txt });
                double midtermLab = ComputeAverage(new TextBox[] { MT_Lab1txt, MT_Lab2txt, MT_Lab3txt, MT_Lab4txt });
                double midtermQuiz = ComputeAverage(new TextBox[] { MT_Quiz1txt, MT_Quiz2txt, MT_Quiz3txt });
                double midtermLabEx = ComputeAverage(new TextBox[] { MT_Labex1txt, MT_Labex2txt });
                double midtermWritten = ParseScore(MT_Examtxt);

                double midtermGrade = (midtermCP * 0.10) + (midtermLab * 0.10) + (midtermQuiz * 0.20) + (midtermLabEx * 0.20) + (midtermWritten * 0.40);
                txtMidtermResult.Text = midtermGrade.ToString("0.00");

                double finalsCP = ComputeAverage(new TextBox[] { Finals_CPtxt });
                double finalsLab = ComputeAverage(new TextBox[] { Finals_Labextxt });
                double finalsQuiz = ComputeAverage(new TextBox[] { Finals_quizestxt });
                double finalsProject = ComputeAverage(new TextBox[] { Finals_projecttxt, Finals_presenttxt, Finals_Manutxt });
                double finalsWritten = ParseScore(Finals_examtxt);

                double finalsGrade = (finalsCP * 0.05) + (finalsLab * 0.10) + (finalsQuiz * 0.20) + (finalsProject * 0.25) + (finalsWritten * 0.40);
                txtFinalsResult.Text = finalsGrade.ToString("0.00");

                double finalGrade = (prelimGrade * 0.33) + (midtermGrade * 0.33) + (finalsGrade * 0.33);
                txtFinalComputedGrade.Text = finalGrade.ToString("0.00");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in all fields.");
            }
            catch (ArgumentOutOfRangeException)
            {
                MessageBox.Show("Score cannot be greater than the total (10).");
            }
        }

        private double ParseScore(TextBox tb)
        {
            if (double.TryParse(tb.Text, out double score))
            {
                double totalPossible = 10;

                if (score > totalPossible)
                {
                    throw new ArgumentOutOfRangeException();
                }

                return (score / totalPossible) * 60 + 40;
            }
            return 0;
        }

        private double ComputeAverage(TextBox[] textboxes)
        {
            double sumOfPercentages = 0;
            for (int i = 0; i < textboxes.Length; i++)
            {
                sumOfPercentages += ParseScore(textboxes[i]);
            }
            return sumOfPercentages / textboxes.Length;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllTextboxes(this);
        }

        private void ClearAllTextboxes(Control container)
        {
            foreach (Control ctrl in container.Controls)
            {
                if (ctrl is TextBox tb) tb.Clear();
                if (ctrl.HasChildren) ClearAllTextboxes(ctrl);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
