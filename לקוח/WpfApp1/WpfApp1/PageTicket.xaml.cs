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
    /// Interaction logic for PageTicket.xaml
    /// </summary>
    public partial class PageTicket : Page
    {
        Event uc;
        public PageTicket(Event uc)
        {
            InitializeComponent();
            this.uc = uc;   
            this.DataContext = uc;
            try
            {
                imgPic.Source = Global.GetImage(uc.Pic);
            }
            catch (Exception)
            {


            }
            if (uc.EventTime == 9)
            {
                txtEventTime.Text = "9:30";
            }
            if (uc.EventTime == 15)
            {
                txtEventTime.Text = "15:30";
            }
            if (uc.EventTime == 19)
            {
                txtEventTime.Text = "19:30";
            }
        }

        private void btnForTicket_Click(object sender, RoutedEventArgs e)
        {

            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageSeats());
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
