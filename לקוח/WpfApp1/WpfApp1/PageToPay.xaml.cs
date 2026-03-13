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
    /// Interaction logic for PageToPay.xaml
    /// </summary>
    public partial class PageToPay : Page
    {
        Oorder o;
        public PageToPay( )
        {
            InitializeComponent();
            this.o = Global.oorder;
            string[] sMonth = new string[13];
            string[] sYear = new string[6];
            for (int i = 1; i < 13; i++)
            {
                sMonth[i] = i.ToString();
            }
            for (int i = 0; i < 6; i++)
            {
                sYear[i] = (DateTime.Today.Year + i).ToString();
            }
            cmbMnth.ItemsSource = sMonth;
            cmbYear.ItemsSource= sYear;
       
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            //מילוי פרטי ההזמנה והוספת ההזמנה לדטה בייס
            o.Digits=txtDigits.Text;
            o.Creditnumber=txtCreditnumber.Text;
            DateTime d1 = new DateTime(Convert.ToInt32(cmbYear.Text), Convert.ToInt32(cmbMnth.Text), 1);
            o.Validity = d1;
           Global.Service.InsertOorder(o);
         
            o= Global.Service.SelectAllOorder().Last();
            
            //עדכון הכרטיסים במספר ההזמנה שלי. כלומר, קנית הכרטיסים עצמם
            foreach (Ticket ticket in Global.listT)
            {
                ticket.OrderCode = o;
                Global.Service.UpdateTicket(ticket);

            }
           
        NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new PageFinish());
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }
    }
}
