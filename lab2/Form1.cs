using System.Windows.Forms;

namespace lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        ////////////////////////////////////////////////////

        public int RecursiveFactorial(int n)
        {
            if (n == 0) return 1;
            return n * RecursiveFactorial(n - 1);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int number = int.Parse(textBox1.Text);
            int result = RecursiveFactorial(number);
            label2.Text = $"Factorial: {result}";
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }

        ////////////////////////////////////////////////////


        public int RecursiveSum(int[] numbers, int n)
        {
            if (n == 0) return numbers[0];
            return numbers[n] + RecursiveSum(numbers, n - 1);
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] numbers = textBox2.Text.Split(',').Select(int.Parse).ToArray();
            int result = RecursiveSum(numbers, numbers.Length - 1);
            label3.Text = $"Sum of Arrays: {result}";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        ////////////////////////////////////////////////////


        public int RecursiveFibonacci(int n)
        {
            if (n == 0) return 0;
            if (n == 1) return 1;
            return RecursiveFibonacci(n - 1) + RecursiveFibonacci(n - 2);
        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox3.Text, out int n) && n >= 0)
            {
                int result = RecursiveFibonacci(n);
                label5.Text = $"Fibonacci({n}) = {result}";
            }
            else
            {
                label5.Text = "Enter a valid non-negative integer.";
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        public double RecursivePower(double x, int n)
        {
            if (n == 0) return 1;
            if (n > 0) return x * RecursivePower(x, n - 1);
            return 1 / RecursivePower(x, -n);
        }


        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (double.TryParse(textBox4.Text, out double x) &&
                int.TryParse(textBox5.Text, out int n))
            {

                double result = RecursivePower(x, n);
                label7.Text = $"{x}^{n} = {result}";
            }
            else
            {

                label7.Text = "not valid number.";
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
