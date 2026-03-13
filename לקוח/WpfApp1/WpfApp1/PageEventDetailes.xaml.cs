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
    /// Interaction logic for PageEventDetailes.xaml
    /// </summary>
    public partial class PageEventDetailes : Page
    {
        Event ee;
        List<EventProducer> producer;
        EventProducer EventProducer;
        List<Event> events;
             
        public PageEventDetailes()
        {
            InitializeComponent();
            

            ee = new Event();
            producer = new List<EventProducer>();
            events = new List<Event>();
            this.producer = Global.Service.SelectAllEventProducer().Where(x => x.People.Id == Global.eventProducer.People.Id).ToList();
            EventProducer = producer[0];
            events = Global.Service.SelectAllEvent().Where(x => x.ProducerCode.Id == EventProducer.Id).ToList();
            ee = events[0];

            this.DataContext = ee;

            try
            {
                imgPic.Source = Global.GetImage(ee.Pic);
            }
            catch (Exception)
            {

            }



        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
