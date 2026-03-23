using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Abstractions
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}