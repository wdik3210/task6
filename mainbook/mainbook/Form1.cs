using System;
using System.Windows.Forms;

namespace mainbook
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShowBook_Click(object sender, EventArgs e)
        {
            listBoxBook.Items.Clear();

            Book book = new Book();

            book.title = "Мастер и Маргарита";
            book.author = "Михаил Булгаков";
            book.year = 1967;

            listBoxBook.Items.Add(book.DisplayInfo());

            listBoxBook.Items.Add("Название: " + book.title);
            listBoxBook.Items.Add("Автор: " + book.author);
            listBoxBook.Items.Add("Год издания: " + book.year);
        }
    }
}