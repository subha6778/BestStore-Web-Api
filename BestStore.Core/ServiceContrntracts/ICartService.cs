using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;

namespace ServiceContracts
{
    public interface ICartService
    {
        Task<CartDto> GetCartAsync(string productIdentifiers);
    }
}
