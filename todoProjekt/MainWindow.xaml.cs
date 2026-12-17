using System.Collections.ObjectModel;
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

        public ObservableCollection<string> zadania { get; set; } = new ObservableCollection<string>();
        public MainWindow()
        {
            InitializeComponent();
            listView.ItemsSource = zadania;
        }

        public string tytul = "";
        public string termin = "";

   

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tytulBox.Text) && !datePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Nie podano tytułu i daty", "Błąd");
            }
            else if (string.IsNullOrEmpty(tytulBox.Text)) {
                MessageBox.Show("Nie podano tytulu", "Błąd");
            }
            else if (!datePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Nie wybrano daty", "Błąd");
            }
            else
            {
                tytul = tytulBox.Text;
                termin = datePicker.SelectedDate.Value.ToString("dd.MM.yyyy");
                zadania.Add($"{tytul} -> {termin}");

                tytulBox.Text = "";
                datePicker.SelectedDate = null;
                
            }

        }

       
    }
}