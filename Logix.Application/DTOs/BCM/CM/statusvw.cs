using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Domain.BCM.CM;

namespace Logix.Application.DTOs.BCM.CM
{
    public class Statusvw
    {
       public long Id { get; set; }
        public string Name { get; set; }
        public long count { get; set; }
        public string Color { get; set; }
        public long Value { get; set; }
        public List<BcmCmRequestVw>? request { get; set; }
    }


}
