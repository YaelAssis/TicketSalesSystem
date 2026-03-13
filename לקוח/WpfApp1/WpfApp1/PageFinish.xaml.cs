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
    /// Interaction logic for PageFinish.xaml
    /// </summary>
    public partial class PageFinish : Page
    {
        public PageFinish()
        {
            InitializeComponent();
            //ריקון הסלים והטוטל וכול... בתוך הגלובל לשם קניה חדשה
            Global.tzover = 0;
            Global.listT = null;
            Global.listT = new List<Ticket>();

        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
