using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task4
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

        private void button1_Click(object sender, EventArgs e)
        {
            int[] numbers = { 3, 1, 5, 2, 4 };
            int[] sortedNumbers = BubbleSort(numbers);
            listBox1.DataSource = sortedNumbers;
        }
    }
}
