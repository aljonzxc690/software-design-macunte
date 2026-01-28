using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task5.B
{
    public partial class Form1 : Form
    {



        public Form1()
        {
            InitializeComponent();
        }

        public int[] BubbleSort(int[] numbers)
        {
            bool flag = true;
            int temp;
            int numLength = numbers.Length;

            for (int i = 1; (i <= (numLength - 1)) && flag; i++)
            {
                flag = false;
                for (int j = 0; j < (numLength - 1); j++)
                {
                    if (numbers[j + 1] < numbers[j])
                    {
                        temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                        flag = true;
                    }
                }
            }
            return numbers;
        }

        public int[] ReverBubSort(int[] number)
        {
            
            bool flag = true;
            int temp;
            int numLength = number.Length;

            for (int i = 1; (i <= (numLength - 1)) && flag; i++)
            {
                flag = false;
                for (int j = 0; j < (numLength - 1); j++)
                {
                    if (number[j + 1] > number[j])
                    {
                        temp = number[j];
                        number[j] = number[j + 1];
                        number[j + 1] = temp;
                        flag = true;
                    }
                }
            }
            return number;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] number = { 3, 1, 5, 2, 4 };
            int[] numbers = { 3, 1, 5, 2, 4 };
            int[] sortedNumbers = BubbleSort(numbers);
            int[] reverNumbers = ReverBubSort(number);
            listBox1.DataSource = sortedNumbers;
            listBox2.DataSource = reverNumbers;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
