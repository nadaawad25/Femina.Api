using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Core.Models
{
    public class Photo : BaseEntity<int>
    {
        public string ImageName { get; set; }
        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }


    }
}
