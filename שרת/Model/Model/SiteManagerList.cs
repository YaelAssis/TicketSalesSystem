using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class SiteManagerList : List<SiteManager>
    {
        public SiteManagerList()
        {
        }
        public SiteManagerList(IEnumerable<SiteManager> list) : base(list)
        {
        }
        public SiteManagerList(IEnumerable<BaseEntity> list) : base(list.Cast<SiteManager>().ToList())
        {
        }

    }
}
