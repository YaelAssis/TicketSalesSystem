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
    /// Interaction logic for PageIsNew.xaml
    /// </summary>
    public partial class PageIsNew : Page
    {
        public PageIsNew()
        {
            InitializeComponent();
        }

        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            List<EventProducer> eventProducers = Global.Service.SelectAllEventProducer().ToList();
            NewEventProducer ee = new NewEventProducer(new EventProducer(), "NEW");
            ee.ShowDialog();
            NavigationService n = NavigationService.GetNavigationService(this);
            Event ev = new Event();
            ev.EventDate = DateTime.Now.AddDays(1) ;
            ev.ProducerCode = Global.eventProducer;
            n.Navigate(new NewEvents(ev, "NEW"));
        }

        private void btnSghinIn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageEnterPassword());
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
