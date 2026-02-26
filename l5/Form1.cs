using static System.Runtime.InteropServices.JavaScript.JSType;

namespace l5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int n1 = (int)numericUpDown1.Value;
            int n2 = (int)numericUpDown2.Value;
            int n3 = (int)numericUpDown3.Value;
            int n4 = (int)numericUpDown4.Value;
            int n5 = (int)numericUpDown5.Value;

            int[] mas = { n1, n2, n3, n4, n5 };

            int last = mas[mas.Length - 1];

            for (int i = mas.Length - 1; i > 0; i--)
            {
                mas[i] = mas[i - 1];
            }

            mas[0] = last;

            label1.Text = "";
            for (int i = 0; i < 5; i++)
            {
                label1.Text += mas[i] + " ";
            }

        }
    }
}
