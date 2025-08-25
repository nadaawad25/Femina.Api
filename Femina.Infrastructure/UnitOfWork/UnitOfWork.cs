using AutoMapper;
using Femina.Core.Interfaces;
using Femina.Infrastructure.Data.Contexts;
using Femina.Infrastructure.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FeminaDbContext _feminaDbContext;
        private Hashtable _repositories;
        private Hashtable _Plainrepositories;
        private IMapper _mapper;
        public UnitOfWork(FeminaDbContext feminaDbContext, IMapper mapper)
        {
            _feminaDbContext = feminaDbContext;
            _mapper = mapper;
        }


        public void Dispose()
        {
            _feminaDbContext.Dispose();
        }

        public IGenericRepository<TEntity, SDto> Repository<TEntity, SDto>()
            where TEntity : class
            where SDto : class
        {
            if(_repositories == null)
                _repositories = new Hashtable();
            var type = typeof(TEntity).Name;
            if (! _repositories.ContainsKey(type))
            {
                var repository = new GenericRepository<TEntity, SDto>(_feminaDbContext, _mapper);
                _repositories.Add(type, repository);
            }
            return (IGenericRepository<TEntity , SDto>)_repositories[type];
        }

        public IGenericRepository<T> Repository<T>() where T : class
        {
            if(_Plainrepositories == null)
                _Plainrepositories = new Hashtable();
            var type = typeof(T).Name;
            if (!_Plainrepositories.ContainsKey(type))
            {
                var repository = new GenericRepository<T>(_feminaDbContext);
                _Plainrepositories.Add(type, repository);
            }
            return (IGenericRepository<T>)_Plainrepositories[type];
        }

        public async Task<int> SaveAsync()
        {
            return await _feminaDbContext.SaveChangesAsync();
        }
    }
}
