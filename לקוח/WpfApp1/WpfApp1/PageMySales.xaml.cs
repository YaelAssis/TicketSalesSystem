using LiveCharts.Wpf;
using LiveCharts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp1.ServiceReference1;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for PageMySales.xaml
    /// </summary>
    public partial class PageMySales : Page
 
    {
        public SeriesCollection SeriesCollection { get; set; }
        List<Ticket> tt;
        List<Ticket> listTicketLocal;
        Event eve;

        public PageMySales()
        {
            
            InitializeComponent();
            


           
              
            SeriesCollection = new SeriesCollection
    {
        new PieSeries
        {
            Title = "נמכר",
            Values = new ChartValues<double> { Global.pie },
            DataLabels = true
        },
        new PieSeries
        {
            Title = "לא נמכר",
            Values = new ChartValues<double> { 198-Global.pie },
            DataLabels = true
        },

    };

            DataContext = this;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}


