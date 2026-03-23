using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StoreApp.Abstractions.Services
{
    public interface IDiscountService
    {
        Task<decimal> SetDiscountByCategoryAsync (int CategoryId);
    }
}