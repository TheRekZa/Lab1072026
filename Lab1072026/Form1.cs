namespace Lab1072026
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TextShape triangle = new TextShape();
            triangle.letter = "X";
            triangle.height = 9;
            triangle.DrawTriangle();
            textBox1.Text = triangle.result;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TextShape rectriangle = new TextShape(5,7);
            rectriangle.letter = "O";
            rectriangle.DrawRectriangle();
            textBox1.Text = rectriangle.result;
        }
    }
}
