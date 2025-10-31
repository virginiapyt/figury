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

namespace figury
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
          bool poprawnea = double.TryParse(atxt.Text, out double a);
          bool poprawneb = double.TryParse(btxt.Text, out double b);
          bool poprawnec = double.TryParse(ctxt.Text, out double c);

            if( poprawnea && poprawneb && poprawnec)
            {
                if ((a + b) > c && (a + c) > b && (b + c) > a)
                {
                    double p = ((a + b + c) / 2);
                    double pole = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
                    placeForResult.Text = $"Pole trójkąta to {pole:F2}";
                }
                else
                {
                    MessageBox.Show("nieprawidłowe odcinki");
                }
            }
            else
            {
                MessageBox.Show("błędne dane wejściowe");
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            bool poprawner = double.TryParse(rtxt.Text, out double r);
            if (poprawner)
            {
                if(r > 0)
                {
                    double obwod = 2 * Math.PI * r;
                    double pole = Math.PI * r * r;
                    wynik.Text = $"obwod koła to: {obwod:F2} \n pole koła to: {pole:F2}"; 
                   
                }
            }
            else
            {
                MessageBox.Show("nie poprawne dane wejsciowe");
            }
        }

        private void potega_Click(object sender, RoutedEventArgs e)
        {
            bool valida=int.TryParse(liczbaa.Text,out int a);
            bool validn=int.TryParse(liczban.Text,out int n);
            if (valida && validn)
            {
                int potega = 1;
                for (int i = 0; i < n; i++)
                    potega *= a;
                wynikpotegi.Text = $"{a} do {n} = {potega:N0}";
            }
            else 
            {
                MessageBox.Show("złe dane");
            }
        }
    }
}