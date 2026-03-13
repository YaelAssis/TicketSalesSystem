using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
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
    /// Interaction logic for NewEvents.xaml
    /// </summary>
    public partial class NewEvents : Page
    {
        string pageStatus;
        Event  Eevent;
        EventProducer ev;

        public NewEvents(Event eve, string status)
        {
            InitializeComponent();
            this.Eevent = eve;
            this.DataContext = Eevent;
            
            this.pageStatus = status;
            MiluyCmb();
            dateB.DisplayDateStart = DateTime.Now.AddDays(1);

            try
            {
                imgPic.Source = Global.GetImage(eve.Pic);
            }
            catch (Exception)
            {

            }
        }

       
        public void MiluyCmb()
        {

            string[] cm1 = new string[] { "9:00-14:00-שעות הבוקר", "15:00-18:00-שעות הצהריים", "19:00-12:00-שעות ערב" };

            cmbTime.ItemsSource = cm1;



            string[] cm2 = new string[] { "אומנות","מוזיקה","סרטים","קסמים","תאטרון","סטנד-אפ","כנסים","התרמת המונים","מסיבות","כללי" };
            cmbTypeEvent.ItemsSource = cm2;
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            //this.DataContext = null;
            //this.DataContext = Eevent;

            if (rdAM.IsChecked == true )
            {
                Eevent.DayOrNight = rdAM.IsChecked.ToString();
                Eevent.EventTime = 9;
                //Eevent.EventTime.ToString("9:00");
            }
            if (rdAP.IsChecked == true)
            {
                Eevent.DayOrNight = rdAM.IsChecked.ToString();
                Eevent.EventTime = 15;

                //Eevent.EventTime.ToString("15:00");
            }
            else
            {
                Eevent.DayOrNight = rdPM.IsChecked.ToString();
                Eevent.EventTime = 19;

                //Eevent.EventTime.ToString("19:00");

            }
            Eevent.ProducerCode = Global.eventProducer;
            if (pageStatus == "NEW")
            {
                Global.Service.InsertEvent(Eevent);
                Eevent=Global.Service.SelectAllEvent().Last();
                //הוספת כרטיסים לארוע
                int row = 18;
                int col = 11;
                int seat = 1;
                for (int i = 1; i <= row; i++)
                {
                    for (int j   = 1;j <= col; j++)
                    {
                        Ticket t = new Ticket();
                        t.SeatNumber = seat++;
                        t.ColNum = j;
                        t.RowNum = i;
                        t.EventCode = Eevent;
                        t.OrderCode = Global.Service.SelectAllOorder().ToList()[0];
                        Global.Service.InsertTicket(t);
                    }
                    
                }
            }
                 NavigationService n = NavigationService.GetNavigationService(this);
                     n.Navigate(new PageEventProducer(Global.eventProducer, "UPDATE"));
            //if (txtEventName.Text != null || dateB.SelectedDate != null || cmbTime.Text != null)
            //{
            //    if (rdAM.IsChecked == true || rdPM.IsChecked == true)
            //    {
            //        if (cmbTypeEvent.Text != null || txtComments.Text != null || txtTicketPrice.Text != null || txtEventDurtion.Text != null)
            //        {

                  
            //        }
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("יש למלא שדה חובה");
            //}


        }

        private void txtComments_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox textBox = sender as TextBox;
                if (textBox != null)
                {
                    textBox.Text += Environment.NewLine;
                    textBox.CaretIndex = textBox.Text.Length;
                    e.Handled = true;
                }
            }
        }

        private void txtEventName_TextChanged(object sender, TextChangedEventArgs e)
        {
            dateB.IsEnabled = true;
            cmbTime.IsEnabled=true;
            if (txtEventName.Text.Length==0)
            {

                ErrorTextBlock.Visibility = Visibility.Visible;
            }
            else
            {

                ErrorTextBlock.Visibility = Visibility.Collapsed;
            }
        }

        private void cmbTime_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            rdAM.IsEnabled = true;
            rdPM.IsEnabled = true;
            rdAP.IsEnabled = true;

        }

        private void txtEventDurtion_TextChanged(object sender, TextChangedEventArgs e)
        {
            cmbTypeEvent.IsEnabled = true;

        }

        private void cmbTypeEvent_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            txtComments.IsEnabled = true;

        }

        private void txtComments_TextChanged(object sender, TextChangedEventArgs e)
        {
            txtTicketPrice.IsEnabled = true;

        }

        private void rdPM_Checked(object sender, RoutedEventArgs e)
        {
            txtEventDurtion.IsEnabled = true;

        }

        private void rdAM_Checked(object sender, RoutedEventArgs e)
        {
            txtEventDurtion.IsEnabled = true;

        }

        private void btnPic_Click(object sender, RoutedEventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == true)
            {
                Uri fileUri = new Uri(ofd.FileName);
                imgPic.Source = new BitmapImage(fileUri);
            }
            txtPic.Text = ofd.SafeFileName;
            Eevent.Pic = txtPic.Text;
            Global.SaveImage(ofd.FileName);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("?האם ברצונך לחזור לדף הבית", "אתה בטוח", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            switch (result)
            {
                case MessageBoxResult.Yes:
                    ev = Global.Service.SelectAllEventProducer().Last();
                    Global.Service.DeleteEventProducer(ev);
                    NavigationService nn = NavigationService.GetNavigationService(this);
                    nn.Navigate(new AllEvents());
                break;
                case MessageBoxResult.No:
                    
                break;
                
            }

            
        }

        private void dateB_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            DateTime selectedDate = (DateTime)dateB.SelectedDate;
            DateTime d1 = Convert.ToDateTime(dateB.SelectedDate).AddDays(-1);
            DateTime d2 = Convert.ToDateTime(dateB.SelectedDate).AddDays(1);
            List<Event> dates = new List<Event>();
            dates = Global.Service.SelectAllEvent().Where(e1 => e1.EventDate == selectedDate).ToList();
            if (dates.Count != 0)
            {
                MessageBox.Show("תאריך זה כבר נבחר על ידי משתמש אחר", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);

            }
            
        }

        private void rdAP_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
