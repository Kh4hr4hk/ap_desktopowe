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

namespace WpfApp8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public string tytul;
        public string termin;

        private void tytulBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        private void terminBox_TextChanged(object sender, TextChangedEventArgs e)
        {
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tytulBox.Text) && !datePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Błąd", "Nie podano tytułu i daty");
            }
            else if (string.IsNullOrEmpty(tytulBox.Text)) {
                MessageBox.Show("Błąd", "Nie podano tytulu");
            }
            else if (!datePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Błąd", "Nie wybrano daty");
            }
            else
            {
                tytul = tytulBox.Text;
                
            }

        }

        private void ListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}