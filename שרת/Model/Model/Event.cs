using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Event:BaseEntity
    {
        public EventProducer ProducerCode { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }
        public int EventTime { get; set; }
        public string DayOrNight { get; set; }
        public double TicketPrice { get; set; }
        public string Comments { get; set; }
        public string TypeEvent { get; set; }
        public int EventDurtion { get; set; }
        public string Pic { get; set; }
    }
}
