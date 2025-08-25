using Femina.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Infrastructure.Specifications
{
    public class SpecificationEvaluator<TEntity> where TEntity : class
    {
        public static IQueryable<TEntity> GetQuery(IQueryable<TEntity> inputQuery, IBaseSpecification<TEntity> specification)
        {
            var query = inputQuery;

            if (specification.Criteria != null)
                query = query.Where(specification.Criteria);

            if (specification.Filters != null)
                query = specification.Filters.Aggregate(query, (current, filter) => query.Where(filter));

            if (specification.Includes != null)
                query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));

            if (specification.IncludeString != null)
                query = specification.IncludeString.Aggregate(query, (current, include) => current.Include(include));

            if (specification.GroupBy != null)
                query = query.GroupBy(specification.GroupBy).SelectMany(x => x);

            if (specification.orderBy != null)
                query = query.OrderBy(specification.orderBy);

            if (specification.OrderByDecending != null)
                query = query.OrderByDescending(specification.OrderByDecending);

            return query;
        }
    }
}
