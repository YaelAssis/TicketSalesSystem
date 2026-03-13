using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class OrderList : List<Oorder>
    {
        public OrderList()
        {
        }
        public OrderList(IEnumerable<Oorder> list) : base(list)
        {
        }
        public OrderList(IEnumerable<BaseEntity> list) : base(list.Cast<Oorder>().ToList())
        {
        }

    }
}
