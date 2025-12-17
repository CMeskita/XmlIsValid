using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XmlIsValid_CORE.Domain.Interfaces
{
    public interface IUnitofWork
    {
        IXmlRepository XmlRepository { get; }
        IUserRepository UserRepository { get; }
        void BeginTransaction();
        void CommitTransaction();
        Task<int> CommitAsync();
        void Rollback();
    }
}
