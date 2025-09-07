using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    
    public partial class Form1 : Form
    {

        double num1, num2, result;
        string operation;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }
        

        private void btn1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")  
            {
                textBox1.Text = btn1.Text;   
            }
            else
            {
                textBox1.Text += btn1.Text;  
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")   
            {
                textBox1.Text = btn2.Text;   
            }
            else
            {
                textBox1.Text += btn2.Text; 
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = btn3.Text;
            }
            else
            {
                textBox1.Text += btn3.Text;
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "0")
            {
                textBox1.Text = btn4.Text;
            }
            else
            {
                textBox1.Text += btn4.Text;
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "0")
            {
                textBox1.Text = btn5.Text;
            }
            else
            {
                textBox1.Text += btn5.Text;
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = btn6.Text;
            }
            else
            {
                textBox1.Text += btn6.Text;
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "0")
            {
                textBox1.Text = btn7.Text;
            }
            else
            {
                textBox1.Text += btn7.Text;
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "0")
            {
                textBox1.Text = btn8.Text;
            }
            else
            {
                textBox1.Text += btn8.Text;
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = btn9.Text;
            }
            else
            {
                textBox1.Text += btn9.Text;
            }
        }

        private void ADDbtn_Click(object sender, EventArgs e)
        {
            operation = ADDbtn.Text;
            num1 = double .Parse(textBox1.Text);
            textBox1.Clear();
        }
                      
        private void SUBTRACTbtn_Click(object sender, EventArgs e)
        {
            operation = SUBTRACTbtn.Text;
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void MULTIPLYbtn_Click(object sender, EventArgs e)
        {
            operation = MULTIPLYbtn.Text;
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void DIVIDEbtn_Click(object sender, EventArgs e)
        {
            operation = DIVIDEbtn.Text;
            num1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            num2 = double.Parse(textBox1.Text);

            if (operation == ADDbtn.Text)
            {
                result = num1 + num2;
                textBox1.Text = result.ToString();
                listBoxHistory.Items.Add($"{num1} + {num2} = {result}");

            }
            if (operation == SUBTRACTbtn.Text)
            {
                result = num1 - num2;
                textBox1.Text = result.ToString();
                listBoxHistory.Items.Add($"{num1} - {num2} = {result}");


            }
            if (operation == MULTIPLYbtn.Text)
            {
                result = num1 * num2;
                textBox1.Text = result.ToString();
                listBoxHistory.Items.Add($"{num1} * {num2} = {result}");
            }
            if (operation == DIVIDEbtn.Text)
            {
                if (num2 == 0)
                {
                    MessageBox.Show("Cannot be Divided by 0.");
                }
                result = num1 / num2;
                textBox1.Text = result.ToString();
                listBoxHistory.Items.Add($"{num1} / {num2} = {result}");
            }
        }

        private void SQREbtn_Click(object sender, EventArgs e)
        {
            
            num1 = double.Parse(textBox1.Text);
            result = num1 * num1;
            textBox1.Text=result.ToString();
            listBoxHistory.Items.Add($"{num1}² = {result}");
        }

        private void INVERSEbtn_Click(object sender, EventArgs e)
        {
           
            num1 = double.Parse(textBox1.Text);
            result = 1 / num1;
            textBox1.Text = result.ToString();
            listBoxHistory.Items.Add($"1 / {num1} = {result}");
        }

        private void PERCENTbtn_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            result = num1 / 100;
            textBox1.Text = result.ToString();
            listBoxHistory.Items.Add($"{num1}% = {result}");
        }

        private void SQROOTbtn_Click(object sender, EventArgs e)
        {
            if (num1 < 0)
            {
                MessageBox.Show("Cannot take square root of negative number!");
                return;
            }
            num1 = double.Parse(textBox1.Text);
            result = Math.Sqrt(num1);
            textBox1.Text = result.ToString();
            listBoxHistory.Items.Add($"√{num1} = {result}");
        }

        private void CLEARbtn_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "0";
        }

        private void CEbtn_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = "0";
        }

       
        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1, 1);
                if (textBox1.Text == "") textBox1.Text = "0";
            }

        }

        private void button21_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(textBox1.Text);
            result = -1 *num1;
            textBox1.Text = result.ToString();
            listBoxHistory.Items.Add($"±({num1}) = {result}");
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char ch = e.KeyChar;
            if (char.IsLetter(ch))
            {
                e.Handled = true;
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox1.Text = textBox1.Text + btn0.Text;
        }

        private void DECIMALbtn_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + DECIMALbtn.Text;
        }
    }
}
