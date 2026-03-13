using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Order : BaseEntity
    {
        public DateTime OrderDate { get; set; }
        public double Summry { get; set; }
        public string Creditnumber { get; set; }
        public DateTime Validity { get; set; }
        public string Digits { get; set; }
        public string Email { get; set; }
        public string CustomerName { get; set; }
       

    }
}
