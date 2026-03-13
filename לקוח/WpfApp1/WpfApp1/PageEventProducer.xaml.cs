using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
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
    /// Interaction logic for PageEventProducer.xaml
    /// </summary>
    public partial class PageEventProducer : Page
    {
        string pageStatus;
        EventProducer eventProducer;
        //Oorder o;

        public PageEventProducer(EventProducer evepro, string status)
        {
            this.eventProducer = evepro;
            this.DataContext = eventProducer;
            this.pageStatus = status;
            InitializeComponent();

        }

        private void menu3_Click(object sender, RoutedEventArgs e)
        {
   
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new PageUpdateEventPro(Global.eventProducer, "UPDATE"));
        }

        private void menu1_Click(object sender, RoutedEventArgs e)
        {
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new PageAllOrders());
        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }

        private void menu4_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageMySales());
            
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }

        private void menu2_Click(object sender, RoutedEventArgs e)
        {
       
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new PageEventDetailes()); 
        }

        private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            
                MediaPlayer.Position = TimeSpan.Zero; // מחזיר את הסרטון להתחלה
                MediaPlayer.Play(); // מפעיל שוב את הסרטון
            
        }
    }
}
