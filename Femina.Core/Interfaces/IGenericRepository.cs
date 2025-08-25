using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Core.Interfaces
{
    public interface IGenericRepository<T , S> where T : class where S : class
    {
        Task<PagedList<S>> GetAllPagedAsync(int Pagesize = 0 , int Page =0 , IBaseSpecification<T> specification = null , Expression<Func<T , bool>> predict = null );
        Task<S> GetByIdAsync(int id);
        Task<List<S>> GetAllAsync(Expression<Func<T, bool>>? predict, IBaseSpecification<T> specification = null);
        Task<bool> IsExist(Expression<Func<T , bool>> predict );
        S DeleteAsync(S entity);
        Task<S> UpdateAsync(S entity, bool save = false);
        Task<T> CreateAsync(S entity , bool save = true );
        List<S> DeleteAllAsync(List<S> entities);
        Task<S> GetOneAsync(Expression<Func<T, bool>>? predict, IBaseSpecification<T> specification = null);
        Task<int> GetCountAsync (IBaseSpecification<T> specification = null);
    }

    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(int id);
        Task<T> UpdateAsync (T entity, bool save = false);
        Task<T> CreateAsync (T entity , bool save = true);
        Task<List<T>> GetAllAsync(Expression<Func<T, bool>> expression, IBaseSpecification<T> baseSpecification);
        Task<PagedList<T>> GetAllPagedAsync(int pagesize = 0, int page = 0 , IBaseSpecification<T> specification = null  , Expression<Func<T , bool>> predict = null);
        T DeleteAsync(T entity);
        Task<T> GetOneAsync(Expression<Func<T , bool>> predict , IBaseSpecification<T> specification = null);
       List<T> DeleteAllAsync(List<T> entities);
        
        Task<int> GetCountAsync(IBaseSpecification<T> specification = null);
        Task<int> GetCountAsync(Expression<Func<T , bool>> predict , IBaseSpecification<T> specification = null);

        Task<int> GetDistinctCount(Expression<Func<T , bool>> predict, Expression<Func<T,object>> field  ,IBaseSpecification<T> specification = null);
        decimal GetSum(Expression<Func<T, bool>> predict , Expression<Func<T , decimal>> field , IBaseSpecification<T> specification = null);
        object GetMaxValue(Expression<Func<T , object>> field , Expression<Func<T , bool>>? predict );
        Task<List<T>> ExecSp(string Name, SqlParameter[] param);

    }
}
