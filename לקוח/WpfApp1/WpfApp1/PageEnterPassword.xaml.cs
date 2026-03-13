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
    /// Interaction logic for PageEnterPassword.xaml
    /// </summary>
    public partial class PageEnterPassword : Page
    {
        EventProducer evepro;
        public PageEnterPassword()
        {
            
            InitializeComponent();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            List<EventProducer> eventProducers = Global.Service.SelectAllEventProducer().ToList();
            eventProducers=eventProducers.Where(x=> x.People.PhoneNumber== pswordcode.Password).ToList();
            if (eventProducers.Count==0)
            {
                MessageBox.Show("מספר זה אינו קיים במערכת");
            }
            else
            {
                Global.eventProducer = eventProducers[0];
                MessageBox.Show("שלום ל" + Global.eventProducer.People.FirstName);
                NavigationService nn = NavigationService.GetNavigationService(this);
                nn.Navigate(new PageEventProducer(eventProducers[0], "UPDATE"));
            }
        }
    }
}
