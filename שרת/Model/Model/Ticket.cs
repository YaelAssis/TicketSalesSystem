using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Ticket : BaseEntity
    {
        public int SeatNumber { get; set; }
        public int ColNum { get; set; }
        public int RowNum { get; set; }
        public Oorder OrderCode { get; set; }
        public Event EventCode { get; set; }
    }
}
