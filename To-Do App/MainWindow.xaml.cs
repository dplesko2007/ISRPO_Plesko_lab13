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

namespace To_Do_App
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AddTodoButton_Click(object sender, RoutedEventArgs e)
        {
            string todoText = ToDoInput.Text;
            if (!string.IsNullOrEmpty(todoText))
            {
                TextBlock ToDoItem = new TextBlock()
                {
                    Text = todoText,
                    Margin = new Thickness(10)
                };
                ToDoList.Children.Add(ToDoItem);
                ToDoInput.Clear();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}