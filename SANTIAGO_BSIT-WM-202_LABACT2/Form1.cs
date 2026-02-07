using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Deployment.Application;
using System.Drawing;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SANTIAGO_BSIT_WM_202_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            double num1 = Convert.ToDouble(textBox1.Text); //converst text boxes to double
            double num2 = Convert.ToDouble(textBox2.Text);
            double num3 = Convert.ToDouble(textBox3.Text);
            double num4 = Convert.ToDouble(textBox4.Text);
            double num5 = Convert.ToDouble(textBox5.Text);

            double abs1 = Math.Abs(num1); //math functions
            double abs2 = Math.Abs(num2);
            double abs3 = Math.Abs(num3);
            double abs4 = Math.Abs(num4);
            double abs5 = Math.Abs(num5);

            double sqrt1 = Math.Sqrt(abs1); //squareee root
            double sqrt2 = Math.Sqrt(abs2);
            double sqrt3 = Math.Sqrt(abs3);
            double sqrt4 = Math.Sqrt(abs4);
            double sqrt5 = Math.Sqrt(abs5);

            double floor1 = Math.Floor(num1); //floor divi
            double floor2 = Math.Floor(num2);
            double floor3 = Math.Floor(num3);
            double floor4 = Math.Floor(num4);
            double floor5 = Math.Floor(num5);

            double maximum = Math.Max(abs1, Math.Max(abs2, Math.Max(abs3, Math.Max(abs4, abs5)))); //math max and min
            double minimum = Math.Min(abs1, Math.Min(abs2, Math.Min(abs3, Math.Min(abs4, abs5))));

            string result = "Absolute Values: " + abs1 + ", " + abs2 + ", " + abs3 + ", " + abs4 + ", " + abs5 + "\n" +
                    "Square Roots: " + sqrt1.ToString("F2") + ", " + sqrt2.ToString("F2") + ", " + sqrt3.ToString("F2") + ", " + sqrt4.ToString("F2") + ", " + sqrt5.ToString("F2") + "\n" +
                    "Floor Values: " + floor1 + ", " + floor2 + ", " + floor3 + ", " + floor4 + ", " + floor5 + "\n" +
                    "Maximum Value: " + maximum + "\n" +
                    "Minimum Value: " + minimum;

            labelResult.Text = result;
        }
        private void btnClear_Click_1(object sender, EventArgs e) //clr butt and gonna go back to text box 1
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            labelResult.Text = "Result";
            textBox1.Focus();
        }
        private void btnExit_Click(object sender, EventArgs e) //exit button
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}