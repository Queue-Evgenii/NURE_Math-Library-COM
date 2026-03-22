using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MathDemoD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e) // Додати
        {
            SimpleMath simple = new SimpleMath();
            int a = Convert.ToInt32(op1.Text);
            int b = Convert.ToInt32(op2.Text);
            result.Text = simple.Add(a, b).ToString();
        }

        private void button2_Click(object sender, EventArgs e) // Відняти
        {
            SimpleMath simple = new SimpleMath();
            int a = Convert.ToInt32(op1.Text);
            int b = Convert.ToInt32(op2.Text);
            result.Text = simple.Subtract(a, b).ToString();
        }

        private void button3_Click(object sender, EventArgs e) // Помножити
        {
            SimpleMath simple = new SimpleMath();
            int a = Convert.ToInt32(op1.Text);
            int b = Convert.ToInt32(op2.Text);
            result.Text = simple.Multiply(a, b).ToString();
        }

        private void button4_Click(object sender, EventArgs e) // Розділити
        {
            SimpleMath simple = new SimpleMath();
            int a = Convert.ToInt32(op1.Text);
            int b = Convert.ToInt32(op2.Text);
            if (b != 0)
                result.Text = simple.Divide(a, b).ToString();
            else
                MessageBox.Show("Ділення на нуль!");
        }

        private void button5_Click(object sender, EventArgs e) // AddInt
        {
            ComplexMath complex = new ComplexMath();
            int an = Convert.ToInt32(op1.Text);
            int ak = Convert.ToInt32(op1k.Text);
            int bn = Convert.ToInt32(op2.Text);
            int bk = Convert.ToInt32(op2k.Text);
            int cn, ck;
            complex.AddInterval(an, ak, bn, bk, out cn, out ck);
            result.Text = cn.ToString();
            resultk.Text = ck.ToString();
        }

        private void button6_Click(object sender, EventArgs e) // SubtractInt
        {
            ComplexMath complex = new ComplexMath();
            int cn, ck;
            complex.SubstractInterval(Convert.ToInt32(op1.Text), Convert.ToInt32(op1k.Text),
                                    Convert.ToInt32(op2.Text), Convert.ToInt32(op2k.Text), out cn, out ck);
            result.Text = cn.ToString();
            resultk.Text = ck.ToString();
        }

        private void button7_Click(object sender, EventArgs e) // MultiplyInt
        {
            ComplexMath complex = new ComplexMath();
            int cn, ck;
            complex.MultiplyInterval(Convert.ToInt32(op1.Text), Convert.ToInt32(op1k.Text),
                                     Convert.ToInt32(op2.Text), Convert.ToInt32(op2k.Text), out cn, out ck);
            result.Text = cn.ToString();
            resultk.Text = ck.ToString();
        }

        private void button8_Click(object sender, EventArgs e) // DivideInt
        {
            ComplexMath complex = new ComplexMath();
            int cn, ck;
            complex.DivideInterval(Convert.ToInt32(op1.Text), Convert.ToInt32(op1k.Text),
                                   Convert.ToInt32(op2.Text), Convert.ToInt32(op2k.Text), out cn, out ck);
            result.Text = cn.ToString();
            resultk.Text = ck.ToString();
        }

        private void button9_Click(object sender, EventArgs e) // Sqrt
        {
            SimpleMath simple = new SimpleMath();
            double a = Convert.ToDouble(op1.Text);
            result.Text = simple.Sqrt(a).ToString("F4");
        }

        private void button10_Click(object sender, EventArgs e) // Ln
        {
            SimpleMath simple = new SimpleMath();
            double a = Convert.ToDouble(op1.Text);
            result.Text = simple.Ln(a).ToString("F4");
        }

        private void button11_Click(object sender, EventArgs e) // Lg
        {
            SimpleMath simple = new SimpleMath();
            double a = Convert.ToDouble(op1.Text);
            result.Text = simple.Lg(a).ToString("F4");
        }
    }
}
