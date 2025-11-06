using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Калькулятор_с_граф_интерфейсом
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Button_Number_On_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = ((Button)sender).Text;
            }
            else if (textBox1.Text == "-0")
            {
                textBox1.Text = "-" + ((Button)sender).Text;
            }
            else textBox1.Text = textBox1.Text+((Button)sender).Text;
        }
        private double a = 0;
        private double b = 0;
        private string action = "";


        private void Error_Sound()
        {
            System.Media.SystemSounds.Hand.Play();
        }
        private void Button_Action_On_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                Error_Sound();
                MessageBox.Show("Сначала введите операнд!");
            }
            else
            {
                a = Convert.ToDouble(textBox1.Text);
                action = ((Button)sender).Text;
                textBox1.Clear();
            }
        }
        private void Button_Minus(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text += ((Button)sender).Text;
            }
            else
            {
                if (textBox1.Text == "-")
                {
                    Error_Sound();
                    MessageBox.Show("Сначала введите операнд!");
                }
                else
                {
                    a = Convert.ToDouble(textBox1.Text);
                    action = ((Button)sender).Text;
                    textBox1.Clear();
                }
            }
        }
        private void Point_Button(object sender, EventArgs e)
        {
            if (textBox1.Text.Contains(','))
            {
                Error_Sound();
                MessageBox.Show("Десятичный разделитель возможен лишь в единичном экземпляре!");
            }
            else
            {
                textBox1.Text +=",";
            }
        }
        private void Button_Result(object sender, EventArgs e)
        {

            if (textBox1.Text == "" || textBox1.Text =="-")
            {
                Error_Sound();
                MessageBox.Show("Сначала введите операнд!");
            }
            else
            {
                b = Convert.ToDouble(textBox1.Text);
                switch (action)
                {
                    case "+":
                        textBox1.Text = (a + b).ToString();
                        action = "";
                        break;
                    case "-":
                        textBox1.Text = (a - b).ToString();
                        action = "";
                        break;
                    case "/":
                        if (b == 0)
                        {
                            Error_Sound();
                            MessageBox.Show("На ноль делить нельзя!");
                            break;
                        }
                        else
                        {
                            textBox1.Text = (a / b).ToString();
                            action = "";
                        }
                            break;
                    case "*":
                        textBox1.Text = (a * b).ToString();
                        action = "";
                        break;
                    case "^x":
                        textBox1.Text = (Math.Pow(a,b)).ToString();
                        action = "";
                        break;
                    case "log x":
                        textBox1.Text = (Math.Log(a,b)).ToString();
                        action = "";
                        break;
                    case "√":
                        textBox1.Text = (Math.Pow(a, 1/b)).ToString();
                        action = "";
                        break;
                }
            }
        }

        private void Delete_All(object sender, EventArgs e)
        {
        a = 0;
        b = 0;
        textBox1.Clear();
        }
        private void Delete_One_Character(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                textBox1.Text = textBox1.Text.Substring(0,textBox1.Text.Length - 1);
            }
            else
            {
                Error_Sound();
                MessageBox.Show("Нечего очищать.");
            }
        }

        private void PutInMemory(object sender, EventArgs e)
        {
            textBox2.Text = textBox1.Text;
        }

        private void InsertFromMemory(object sender, EventArgs e)
        {
            if (textBox2.Text == "")
            {
                Error_Sound();
                MessageBox.Show("Память пуста.");
            }
            else textBox1.Text = textBox2.Text;
        }

        private void HatsuneKey(object sender, EventArgs e)
        {
            MessageBox.Show("This is Hatsune Miku calculator. Made in 2025, VSTU, by Timur.");
            MessageBox.Show("This is Hatsune Miku calculator. Made in 2025, VSTU, by Timur.");
            MessageBox.Show("This is Hatsune Miku calculator. Made in 2025, VSTU, by Timur.");
        }

        private void Const_Button(object sender, EventArgs e)
        {
            switch (((Button)sender).Text)
            {
                case "e":
                    textBox1.Text = "2,7182818284";
                    break;
                case "π":
                    textBox1.Text = "3,1415926535";
                    break;
            }
        }
    }
     
}
