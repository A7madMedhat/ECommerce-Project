using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence
{
    internal static class SpecificationsEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity, TKey>(IQueryable<TEntity> EntryPoint
            , ISpecifications<TEntity, TKey> specifications) where TEntity : BaseEntity<TKey>
        {
            IQueryable<TEntity> Query = EntryPoint;
            if (specifications is not null)
            {
                if(specifications.Criteria is not null)
                {
                    Query = Query.Where(specifications.Criteria);
                }  
                if (specifications.IncludeExpressions is not null && specifications.IncludeExpressions.Any())
                {
                    Query = specifications.IncludeExpressions.Aggregate(Query,
                                                          (curr, IncludeExp) => curr.Include(IncludeExp));
                }
            }
            return Query;
        }
    }
}
