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
    /// Interaction logic for NewSiteManager.xaml
    /// </summary>
    public partial class NewSiteManager : Window
    {
        public NewSiteManager(SiteManager siteManager)
        {
            InitializeComponent();
            this.DataContext = siteManager;
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            

            if (pswcode.Password == "1234" )
            {
              this.Close();
              
            }
            else
            {
                MessageBox.Show("הקוד שהזנת שגוי");
            }
            
        }
    }
}
