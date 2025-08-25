using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Core
{
    public class PagedList<T> where T : class
    {
        public PagedList(int pagesize , int page ,List<T> items , int count )
        {
            PageSize = pagesize;
            Page = page;
            Items = items;
            TotalPages = (int)Math.Ceiling(count/ (double) pagesize);
            RecordCount = count;
           
        }
        public int RecordCount { get; set; }
        public List<T> Items { get; set; }
        public int Page { get; set; }

        public int PageSize { get; set; }

        public int TotalPages { get; set; }
        public bool HasPreviousPage => Page >  1;
        public bool HasNextPage => Page < TotalPages;


    }
}
