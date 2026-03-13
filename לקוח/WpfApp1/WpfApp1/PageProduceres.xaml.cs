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
    /// Interaction logic for PageProduceres.xaml
    /// </summary>
    public partial class PageProduceres : Page
    {
        EventProducer eventProducer;
        List<EventProducer> EventProlist;
        List<Event> Eventlist;

        public PageProduceres()
        {
            InitializeComponent();

            EventProlist = Global.Service.SelectAllEventProducer().ToList();
            lvEventProducer.ItemsSource = EventProlist;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }



        private void btnSet_Click(object sender, RoutedEventArgs e)
        {
            eventProducer = lvEventProducer.SelectedItem as EventProducer;
            Global.eventProducer=eventProducer;
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new PageEventDetailes());
        }
    }
}
