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
    /// Interaction logic for PageSeats.xaml
    /// </summary>
    public partial class PageSeats : Page
    {

      
        Ticket t;
        Event eve;
        List<Ticket> listTickThisEv;
        List<Ticket> listTicketByid;
        List<Ticket> listTicketLocal;
        string isavailable ;
        int localy;
        bool chosen =false;

        public PageSeats()
        {

            InitializeComponent();
            
            this.eve= Global.eevent;
            this.DataContext = eve;
            listTicketLocal = new List<Ticket>();
            //listTickThisEv = Global.Service.SelectAllEvents(eve.Id).ToList();
          for (int j = 0; j <= 18; j++)
          {
            listTickThisEv = Global.Service.SelectAllRows(eve.Id, j).ToList();

            
            for (int i = 0; i < listTickThisEv.Count; i++)
            {
                    //הוספת הכרטיס לליסט המקומי שמכיל את כל הכרטיסים של הארוע הנוכחי
              listTicketLocal.Add(listTickThisEv[i]);

                Button b = new Button();
                b.Width = 34;
                b.Height = 34;
                b.Margin=new Thickness(9);
                b.Content = listTickThisEv[i].SeatNumber;
                localy = listTickThisEv[i].SeatNumber;
                b.FontSize= 12;
                b.Tag = listTickThisEv[i].Id;
                b.Background = Brushes.HotPink;
                if (listTickThisEv[i].OrderCode.Id !=1)//עדיין לא מאופשר
                {
                    b.Background = Brushes.Gray;
                    b.Content = "❌";
                    b.IsEnabled = false;
                }
             
                if (listTickThisEv[i].EventCode.Id != 0)
                {
                   
                   b.Click += Button_Click;
                   
                }
                   
                    wrpb.Children.Add(b);
         
                
            }
          }
        }

        private void btnForPay_Click(object sender, RoutedEventArgs e)
        {
          
            
            if (chosen==false)
            {
                MessageBox.Show("לא נבחר מושב");
            }
            if (chosen==true)
            {
                PageMyOrder n = new PageMyOrder();
                n.ShowDialog();
                NavigationService nn = NavigationService.GetNavigationService(this);
                nn.Navigate(new PageSummery());
            }
            
                
            
            
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            Button b = (Button)sender;

            //בודק אם זה הסרה או הוספה
            if (b.Content == "✔")//נבצע הסרה
            {
                chosen = false;
                //Button b = (Button)sender;
                Ticket t = listTicketLocal.Where(ti => ti.Id == Convert.ToInt32(b.Tag)).ToList()[0];
                b.Content = t.SeatNumber;
                b.Background = Brushes.HotPink;
                Global.listT.Remove(t);
                Global.tzover -= Global.eevent.TicketPrice;
                Global.pie--;
                   
                //b.Click += Button_Click;
            }

            else
            {
                chosen = true;
                b.Background = Brushes.Green;
                b.Content = "✔";
                Ticket t = listTicketLocal.Where(ti => ti.Id == Convert.ToInt32(b.Tag)).ToList()[0];
                Global.listT.Add(t);
                Global.tzover += Global.eevent.TicketPrice;
                Global.pie++;


            }

            //   b.Click += Button_Click12;


        }

        //private void Button_Click12(object sender, RoutedEventArgs e)
        //{
        //    chosen = false;
        //    Button b = (Button)sender;
        //    Ticket t = listTicketLocal.Where(ti => ti.Id == Convert.ToInt32(b.Tag)).ToList()[0];
        //    b.Content = t.SeatNumber;
        //    b.Background = Brushes.HotPink;
        //    Global.listT.Remove(t);
        //    Global.tzover -= Global.eevent.TicketPrice;
        //    b.Click += Button_Click;

        //}


        private void Button_Click1(object sender, RoutedEventArgs e)
        {
            NavigationService nn = NavigationService.GetNavigationService(this);
            nn.Navigate(new AllEvents());
        }

      
    }
}
