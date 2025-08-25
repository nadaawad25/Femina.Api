using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Core.Interfaces
{
    public interface IBaseSpecification<T> where T : class
    {
        Expression<Func<T, bool>> Criteria { get; set; }
        List<Expression<Func<T, bool>>> Filters { get; set; }
        List<Expression<Func<T, object>>> Includes { get; set; }
        List<string> IncludeString { get; set; }
        Expression<Func<T , object>> orderBy { get; set; }
        Expression<Func<T,object>> OrderByDecending { get; set; }
        Expression<Func<T , object>> GroupBy { get; set; }

    }
}
