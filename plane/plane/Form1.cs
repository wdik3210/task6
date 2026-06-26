using System;
using System.Windows.Forms;

namespace plane
{
    public partial class Form1 : Form
    {
        Point p1;
        Point p2;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            try
            {
                p1 = new Point();

                p1.X = int.Parse(txtX1.Text);
                p1.Y = int.Parse(txtY1.Text);
                p2.X = int.Parse(txtX2.Text);
                p2.Y = int.Parse(txtY2.Text);

                listBox1.Items.Clear();

                listBox1.Items.Add("Точка 1:");
                listBox1.Items.Add(p1.PrintCoordinates());

                listBox1.Items.Add("");

                listBox1.Items.Add("Точка 2:");
                listBox1.Items.Add(p2.PrintCoordinates());
            }
            catch
            {
                MessageBox.Show("Введите целые числа!");
            }
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            p1.Move(5, -3);

            listBox1.Items.Add("");
            listBox1.Items.Add("После Move(5, -3):");
            listBox1.Items.Add(p1.PrintCoordinates());
        }
    }
}