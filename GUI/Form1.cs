namespace GUI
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

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void enter_Click(object sender, EventArgs e)
        {
            string a = input.Text;
            output.Text = "Haloo " + a;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            output.Clear();            
        }
    }
}
