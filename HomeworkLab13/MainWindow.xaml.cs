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

namespace HomeworkLab13
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        }
        int count = -1;
        private void Statement_Click(object sender, RoutedEventArgs e)
        {
            List<string> StatementList = new List<string> {"Когда Стетхем говорит <<Hello World>>, мир отвечает <<Простите, сэр!>>", "Чак Норрис не спит, он ждет.", "Я хочу в Австралию потому что кенгуру - смесь зайцев, зебр и Майка Тайсона." };
            count += 1;
            StatementHM.Content = StatementList[count];
            if (count == 2)
            {
                count = -1;
            }
        }
    }
}