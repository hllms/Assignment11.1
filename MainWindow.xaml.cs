using Assignment11._1.Models;
using Assignment11._1.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assignment11._1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ICRUD crud;
        Book newBook = new Book();
        Book selectedBook = null;
        public MainWindow(ICRUD _crud)
        {
            InitializeComponent();
            this.crud = _crud;
            dataGridBooks.ItemsSource = crud.GetAllBooks();
            UpdateBookGrid.DataContext = newBook;
        }

        private void UpdateBookforEdit(object sender, RoutedEventArgs e)
        {
            selectedBook = (sender as FrameworkElement).DataContext as Book;
            UpdateBookGrid.DataContext = selectedBook;
        }

        private void AddBook(object sender, RoutedEventArgs e)
        {
            crud.AddBook(newBook);
            MessageBox.Show("Book added successfully!");
            dataGridBooks.ItemsSource = crud.GetAllBooks();
            newBook = new Book();
            UpdateBookGrid.DataContext = newBook;
        }
        private void UpdateBook(object sender, RoutedEventArgs e)
        {
            crud.UpdateBook(selectedBook);
            MessageBox.Show("Book updated successfully!");
            dataGridBooks.ItemsSource = crud.GetAllBooks();
            //selectedBook = null;
            UpdateBookGrid.DataContext = newBook;
        }

        private void DeleteBook(object sender, RoutedEventArgs e)
        {
            var bookToDelete = (sender as FrameworkElement).DataContext as Book;
            crud.DeleteBook(bookToDelete);
            dataGridBooks.ItemsSource = crud.GetAllBooks();
        }
    }
}