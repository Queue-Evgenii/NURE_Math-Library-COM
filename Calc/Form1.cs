using System.Text.RegularExpressions;

namespace Calc
{
    public partial class Form1 : Form
    {
        AutoSvrLib.MathCComponent mathC;

        public Form1()
        {
            InitializeComponent();
            mathC = new AutoSvrLib.MathCComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a = Int32.Parse(textBox1.Text);
            int b = Int32.Parse(textBox2.Text);
            int c = mathC.Add(a, b);
            textBox3.Text = c.ToString();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            int a = Int32.Parse(textBox1.Text);
            int b = Int32.Parse(textBox2.Text);
            int c = mathC.Subtract(a, b);
            textBox3.Text = c.ToString();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            int a = Int32.Parse(textBox1.Text);
            int b = Int32.Parse(textBox2.Text);
            int c = mathC.Multiply(a, b);
            textBox3.Text = c.ToString();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            int a = Int32.Parse(textBox1.Text);
            int b = Int32.Parse(textBox2.Text);
            double c = mathC.Divide(a, b);
            textBox3.Text = c.ToString();
        }
    }
}
