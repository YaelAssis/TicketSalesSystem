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
    /// Interaction logic for UserControl2.xaml
    /// </summary>
    public partial class UserControl2 : UserControl
    {
        Event eveuc; 
        public UserControl2(Event uc)
        {
            InitializeComponent();
            eveuc=new Event();
            eveuc = uc;
            this.DataContext = eveuc;
            try
            {
                imgPic.Source = Global.GetImage(uc.Pic);
            }
            catch (Exception)
            {

            }
            if (eveuc.EventTime==9)
            {
                txtEventTime.Text = "9:30";
            }
            if (eveuc.EventTime == 15)
            {
                txtEventTime.Text = "15:30";
            }
            if (eveuc.EventTime == 19)
            {
                txtEventTime.Text = "19:30";
            }
        }

        private void btnForTicket_Click(object sender, RoutedEventArgs e)
        {
            Global.eevent = this.eveuc;
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageTicket(eveuc));
        }
    }
}
