using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EventList : List<Event>
    {
        public EventList()
        {
        }
        public EventList(IEnumerable<Event> list) : base(list)
        {
        }
        public EventList(IEnumerable<BaseEntity> list) : base(list.Cast<Event>().ToList())
        {
        }

    }
}
