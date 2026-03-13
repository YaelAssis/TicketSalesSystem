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
using WpfAnimatedGif;



namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for OpenWebsite.xaml
    /// </summary>
    public partial class OpenWebsite : Page
    {
        public OpenWebsite()
        {
            InitializeComponent();
            
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            NavigationService n = NavigationService.GetNavigationService(this);
            n.Navigate(new AllEvents());
        }

     

       
    }
}
