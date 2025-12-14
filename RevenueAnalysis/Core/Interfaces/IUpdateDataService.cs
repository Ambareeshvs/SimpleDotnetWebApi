using Dto.Request;
using Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevenueAnalysis.Core.Interfaces
{
    public interface IUpdateDataService
    {
        Task<int> UpdateCsvDataAsync(string csvFilePath);
        Task<decimal> GetTotalRevenue();
        Task<List<ProductResponse>> GetProductList();
        Task<ProductResponse?> GetProductListById(int id);
    }
}
