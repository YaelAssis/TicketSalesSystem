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
    /// Interaction logic for PageAllOrders.xaml
    /// </summary>
    public partial class PageAllOrders : Page
    {
        Oorder oorder;
        List<Oorder> Oorderlist ;
        public PageAllOrders()
        {
            InitializeComponent();
            //this.oorder = oo;
            //this.DataContext = oorder;
            Oorderlist = Global.Service.SelectAllOorder().ToList();
            lvoorder.ItemsSource = Oorderlist;
            EventProducer eventProducer = new EventProducer();
            Event eevent = new Event();
            Ticket ticket = new Ticket();
            //lvoorder.ItemsSource = Global.Service.SelectAllOorder().ToList().Where(u => u.Id == ticket.EventCode.ProducerCode.Id);


        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EventProducer eventProducer = new EventProducer();
            //CmbEvents.ItemsSource = Global.Service.SelectAllEvent().Where(x => x.ProducerCode == eventProducer.Id).ToList();
        }
    }

}
