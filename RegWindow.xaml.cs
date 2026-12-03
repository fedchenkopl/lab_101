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

namespace lab_10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_reg(object sender, RoutedEventArgs e)
        {
            if (Pas_Box.Text != "" && Login_Box.Text != "")
            {
                Window1 window1 = new Window1(Login_Box.Text);
                window1.Show();
                this.Close();
            }
        }

        private void Button_guest(object sender, RoutedEventArgs e)
        {
            Window1 window1 = new Window1("");
            window1.Show();
            this.Close();
        }
    }
}