using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EventProducerList : List<EventProducer>
    {
        public EventProducerList()
        {
        }
        public EventProducerList(IEnumerable<EventProducer> list) : base(list)
        {
        }
        public EventProducerList(IEnumerable<BaseEntity> list) : base(list.Cast<EventProducer>().ToList())
        {
        }

    }
}
