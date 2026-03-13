using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EventProducer:BaseEntity
    {
        public string Type { get; set; }
        public string ComanyName { get; set; }
        public People People { get; set; }
      
    }
}
