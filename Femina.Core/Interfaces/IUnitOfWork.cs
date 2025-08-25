using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Femina.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<TEntity, SDto> Repository<TEntity, SDto>() where TEntity : class where  SDto : class;
        IGenericRepository<T> Repository<T>() where T : class;
        Task<int> SaveAsync();
    }
}
