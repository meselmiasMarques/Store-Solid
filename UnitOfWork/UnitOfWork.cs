using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;
using StoreApp.Abstractions;
using StoreApp.Data;

namespace StoreApp.UnitOfWork
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public async Task SaveChangesAsync()
            => await context.SaveChangesAsync();

        public void Dispose()
            => context.Dispose();
        
    }
}