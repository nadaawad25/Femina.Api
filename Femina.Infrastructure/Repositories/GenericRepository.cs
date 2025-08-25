using AutoMapper;
using Femina.Core;
using Femina.Core.Interfaces;
using Femina.Infrastructure.Data.Contexts;
using Femina.Infrastructure.Specifications;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Infrastructure.Repositories
{
    public class GenericRepository<T,S> : IGenericRepository<T,S> where T : class where S : class
    {
        protected FeminaDbContext _FeminaDbContext { get; set; }
        protected IMapper _mapper { get; set; }
        public GenericRepository(FeminaDbContext feminaDbContext , IMapper mapper)
        {
            _FeminaDbContext = feminaDbContext;
            _mapper = mapper;
        }
        public async Task<T> CreateAsync(S dto, bool save = true)
        {
           T entity =  _mapper.Map<T>(dto);
            await _FeminaDbContext.Set<T>().AddAsync(entity);
            if (save)
               await _FeminaDbContext.SaveChangesAsync();
            return entity;

        }

        public List<S> DeleteAllAsync(List<S> entities)
        {
            _FeminaDbContext.Set<T>().RemoveRange(_mapper.Map<List<T>>(entities));
            return entities;

        }

        public S DeleteAsync(S entity)
        {
            _FeminaDbContext.Set<T>().Remove(_mapper.Map<T>(entity));
            return entity;
        }

        public async Task<List<S>> GetAllAsync(Expression<Func<T, bool>>? predict, IBaseSpecification<T> specification = null)
        {
            IQueryable<T> objQuery;
            if (specification != null)
                objQuery = ApplySpecification(specification);
            else
               objQuery =  _FeminaDbContext.Set<T>();

            if (predict != null)
                objQuery = objQuery.Where(predict);
            var data = await objQuery.ToListAsync();
            var dtos = _mapper.Map<List<S>>(data);
            return dtos;
            
        }

        public async Task<PagedList<S>> GetAllPagedAsync(int Pagesize = 0, int Page = 0, IBaseSpecification<T> specification = null,Expression<Func<T, bool>> predict = null)
        {
            IQueryable<T> objQuery = ApplySpecification(specification);
            if(predict != null)
                objQuery = objQuery.Where(predict);
            var Skip = Page == 1 ? 0 : (Page-1) * Pagesize;
            var ReCount = objQuery.Count();
            var QueryList = await objQuery.Skip(Skip).Take(ReCount).ToListAsync();
            var dtos = _mapper.Map<List<S>>(QueryList);
            PagedList<S> pagedList = new(Pagesize, Page, dtos, ReCount);
            return pagedList;

        }

        public async Task<S> GetByIdAsync(int id)
        {
            var entity =  await _FeminaDbContext.Set<T>().FindAsync(id);
            return _mapper.Map<S>(entity);
        }

        public async Task<int> GetCountAsync(IBaseSpecification<T> specification = null)
        {
             return await ApplySpecification(specification).CountAsync();
        }

        public async Task<S> GetOneAsync(Expression<Func<T, bool>>? predict, IBaseSpecification<T> specification = null)
        {
           IQueryable<T> objQuery =  ApplySpecification(specification);

            if (predict != null)
                objQuery.Where(predict);
            var dto = await objQuery.FirstOrDefaultAsync();
            return _mapper.Map<S>(dto);

        }

        public async Task<bool> IsExist(Expression<Func<T, bool>> predict)
        {
            return await _FeminaDbContext.Set<T>().AllAsync(predict);
        }

        public async Task<S> UpdateAsync(S dto, bool save = false)
        {
            T entity = _mapper.Map<T>(dto);
           _FeminaDbContext.Set<T>().Update(entity);
            if (save)
               await _FeminaDbContext.SaveChangesAsync();
            dto = _mapper.Map<S>(entity);
            return dto;
        }
        private IQueryable<T>  ApplySpecification(IBaseSpecification<T> specification)
        {
            if (specification != null)
                SpecificationEvaluator<T>.GetQuery(_FeminaDbContext.Set<T>().AsQueryable(),specification);
            return _FeminaDbContext.Set<T>().AsQueryable();
        }
    }

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected FeminaDbContext _feminaDbContext;
        public GenericRepository(FeminaDbContext feminaDbContext)
        {
            _feminaDbContext = feminaDbContext;
        }

        public async Task<T> CreateAsync(T entity, bool save = true)
        {
            await _feminaDbContext.Set<T>().AddAsync(entity);
            if(save)
                await _feminaDbContext.SaveChangesAsync();
            return entity;
        }

        public List<T> DeleteAllAsync(List<T> entities)
        {
            _feminaDbContext.Set<T>().RemoveRange(entities);
            return entities;
        }

        public T DeleteAsync(T entity)
        {
            _feminaDbContext.Remove(entity);
            return entity;
        }

        public async Task<List<T>> ExecSp(string Name, SqlParameter[] param)
        {
            StringBuilder strbuilder = new StringBuilder();
            strbuilder.Append($"EXECUTE {Name}");
            strbuilder.Append(string.Join("," ,param.ToList().Select(s => $"@{s.ParameterName}")));
            _feminaDbContext.Database.SetCommandTimeout(180);
            return await _feminaDbContext.Set<T>().FromSqlRaw(strbuilder.ToString() ,param).ToListAsync();
        }

        public async Task<List<T>> GetAllAsync(Expression<Func<T , bool>> predict ,IBaseSpecification<T> baseSpecification )
        {
            IQueryable<T> query = ApplySpecification(baseSpecification);
            if (predict != null)
               _feminaDbContext.Set<T>().Where(predict);
            var data =await query.ToListAsync();
            return data;
        }

        public async Task<PagedList<T>> GetAllPagedAsync(int pagesize = 0, int page = 0, IBaseSpecification<T> specification = null, Expression<Func<T, bool>> predict = null)
        {
            IQueryable<T> query = ApplySpecification(specification);
            if (predict != null)
                query = query.Where(predict);
            var Skip = page == 1 ? 0 : (page - 1) * pagesize;
            int ReCount = query.Count();
            var QueryList =await query.Skip(Skip).Take(ReCount).ToListAsync();
            PagedList<T> objList = new(pagesize, page, QueryList, ReCount);
            return objList;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            var entity =await _feminaDbContext.Set<T>().FindAsync(id);
            return entity;
        }

        public async Task<int> GetCountAsync(IBaseSpecification<T> specification )
        {
            return await ApplySpecification(specification).CountAsync();
        }

        public async Task<int> GetCountAsync(Expression<Func<T, bool>> predict, IBaseSpecification<T> specification = null)
        {
            IQueryable<T> query = ApplySpecification(specification);
            if (predict != null)
                query.Where(predict);
            return await query.CountAsync();
        }

        public async Task<int> GetDistinctCount(Expression<Func<T, bool>> predict, Expression<Func<T, object>> field, IBaseSpecification<T> specification = null)
        {
            IQueryable<T> query = ApplySpecification(specification);
            if(predict != null)
                query.Where(predict);
            return await query.Select(field).Distinct().CountAsync();
        }

        public object GetMaxValue(Expression<Func<T, object>> field, Expression<Func<T, bool>>? predict)
        {
            IQueryable<T> query = _feminaDbContext.Set<T>();
            if(predict != null)
                query = query.Where(predict);
            
            return query.Any() ? query.Max(field) : 0;
        }

        public async Task<T> GetOneAsync(Expression<Func<T, bool>> predict, IBaseSpecification<T> specification = null)
        {
           IQueryable<T> query = ApplySpecification(specification);
            if(predict != null)
                query.Where(predict);
            var entity = await query.FirstOrDefaultAsync();
            return entity;
        }

        public decimal GetSum(Expression<Func<T, bool>> predict, Expression<Func<T, decimal>> field, IBaseSpecification<T> specification = null)
        {
            IQueryable<T> query = ApplySpecification(specification);
            if(predict != null)
                query.Where(predict);
            if (query.Any())
               return query.Sum(field);
            return 0;
        }

        public async Task<T> UpdateAsync(T entity, bool save = false)
        {
            _feminaDbContext.Set<T>().Update(entity);
            if (save)
               await _feminaDbContext.SaveChangesAsync();
            return entity;
        }
        private IQueryable<T> ApplySpecification(IBaseSpecification<T> specification)
        {
            if (specification != null)
               return SpecificationEvaluator<T>.GetQuery(_feminaDbContext.Set<T>().AsQueryable(), specification);
            return _feminaDbContext.Set<T>().AsQueryable();
        }
    }
}
