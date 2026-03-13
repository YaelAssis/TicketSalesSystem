using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using WpfApp1.ServiceReference1;
using System.Drawing;
using System.Windows.Media.Imaging;
using System.IO;
using System.Windows.Documents;

namespace WpfApp1
{
    public static class Global
    {
        public static Service1Client Service = new Service1Client();
        public static EventProducer eventProducer;
        public static SiteManager siteManager;
        public static Event eevent;
        public static Oorder oorder;
        public static Ticket tic;
        public static List<Ticket> listT = new List<Ticket>();
        public static double tzover = 0;
        public static double pie = 0;
        
    public static BitmapImage GetImage(string fileName)
        {
            if (fileName == "")
            {
                return null;
            }
            string path = GetCurrectPath() + @"\Pic\" + fileName;
            if (!File.Exists(path))
            {
                Byte[] imageArr = Service.GetImage(fileName);
                var stream = new MemoryStream(imageArr);
                Image image = Image.FromStream(stream);
                image.Save(path);//שומר את התמונה גם בתקיה המקומית בלקוח
            }
            return new BitmapImage(new Uri(path));

        }
        public static string GetCurrectPath()
        {
            string path = System.IO.Directory.GetCurrentDirectory();

            return path;
        }



        public static string SaveImage(string sourceFileName)
        {
            string fileName = System.IO.Path.GetFileName(sourceFileName);
            string path = Global.GetCurrectPath() + @"\Pic\" + fileName;
            if (!File.Exists(path))
            {
                Byte[] imgArray = File.ReadAllBytes(sourceFileName);
                var stream = new MemoryStream(imgArray);
                Image img = Image.FromStream(stream);
                img.Save(path);
            }
            return fileName;
        }

        public static void SendImage(string fileName) //פעולה השומרת את התמונה בתקית התמונות בשרת
        {
            string path = GetCurrectPath() + @"/Pic/" + fileName;
            Byte[] imArray = File.ReadAllBytes(path);
            Service.SaveImage(imArray, fileName);

        }

    }

}
