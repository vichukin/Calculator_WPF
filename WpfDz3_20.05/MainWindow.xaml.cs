using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfDz3_20._05
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        bool oper = false;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{1}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{1}";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{2}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{2}";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{3}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{3}";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{4}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{4}";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{5}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{5}";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{6}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{6}";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{7}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{7}";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{8}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{8}";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{9}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{9}";
            }
        }

        private void button0_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Text += $"{0}";
                oper = false;
            }
            else
            {
                textBox1.Text += $"{0}";
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox1.Clear();
                textBox2.Clear();
                oper = false;
            }
            if (textBox1.Text == String.Empty)
            {
                textBox1.Text += "0,";
            }
            else
            {
                textBox1.Text += ",";
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox2.Clear();
                oper = false;
            }
            if (textBox1.Text == string.Empty)
            {
                textBox2.Text += "0+";
                textBox1.Clear();
            }
            else
            {
                textBox2.Text += textBox1.Text;
                textBox2.Text += "+";
                textBox1.Clear();
            }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox2.Text += textBox1.Text;
            textBox2.Text += "=";
            string str = textBox2.Text;
            bool r = true;
            int i = 0;
            char? znak = null;
            double? a = null;
            double b;
            string buf = string.Empty;
            while (str[i] != '=')
            {
                if (str[i] == '+')
                {
                    //char[] c = str.ToCharArray();
                    //Array.Resize(ref c, i-1);
                    //string buf = new string(c);
                    //a=double.Parse(buf);
                    znak = str[i];
                    a = double.Parse(buf);
                    buf = string.Empty;
                }
                else if (str[i] == '-' && i != 0 && !(str[i - 1] == '+' || str[i - 1] == '-' || str[i - 1] == '*' || str[i - 1] == '/'))
                {
                    znak = str[i];
                    a = double.Parse(buf);
                    buf = string.Empty;
                }
                else if (str[i] == '/')
                {
                    znak = str[i];
                    a = double.Parse(buf);
                    //if (double.TryParse(buf, out a))
                    //{

                    //}
                    buf = string.Empty;
                }
                else if (str[i] == '*')
                {
                    znak = str[i];
                    a = double.Parse(buf);
                    buf = string.Empty;
                }
                else if (a.HasValue && (str[i + 1] == '+' || str[i + 1] == '-' || str[i + 1] == '*' || str[i + 1] == '/' || str[i + 1] == '='))
                {
                    buf += str[i];
                    b = double.Parse(buf);
                    switch (znak)
                    {
                        case '+':
                            {
                                a += b;
                                break;
                            }
                        case '-':
                            {
                                a -= b;
                                break;
                            }
                        case '*':
                            {
                                a *= b;
                                break;
                            }
                        case '/':
                            {
                                a /= b;
                                break;
                            }
                    }
                    buf = $"{a}";
                }
                else
                {
                    buf += str[i];
                }
                i++;
            }
            oper = true;
            textBox1.Text = $"{a}";
        }

        private void button17_Click(object sender, EventArgs e)
        {

            string str = textBox1.Text;
            char[] s = str.ToCharArray();
            Array.Resize<char>(ref s, s.Length - 1);
            str = new string(s);
            textBox1.Text = str;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == String.Empty)
            {
            }
            else if (textBox1.Text[0] != '-')
            {
                textBox1.Text = "-" + textBox1.Text;
            }
            else
            {
                textBox1.Text = textBox1.Text.Remove(0, 1);

            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox2.Clear();
                oper = false;
            }
            if (textBox1.Text == string.Empty)
            {
                textBox2.Text += "0-";
                textBox1.Clear();
            }
            else
            {
                textBox2.Text += textBox1.Text;
                textBox2.Text += "-";
                textBox1.Clear();
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox2.Clear();
                oper = false;
            }
            if (textBox1.Text == string.Empty)
            {
                textBox2.Text += "0*";
                textBox1.Clear();
            }
            else
            {
                textBox2.Text += textBox1.Text;
                textBox2.Text += "*";
                textBox1.Clear();
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (oper)
            {
                textBox2.Clear();
                oper = false;
            }
            if (textBox1.Text == string.Empty)
            {
                textBox2.Text += "0/";
                textBox1.Clear();
            }
            else
            {
                textBox2.Text += textBox1.Text;
                textBox2.Text += "/";
                textBox1.Clear();
            }
        }

        private void button19_Click(object sender, RoutedEventArgs e)
        {
            if (oper)
            {
                button18_Click(sender, e);
            }
            textBox1.Clear();
        }
    }
}
