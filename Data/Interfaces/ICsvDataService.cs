using Dto.Request;
using Dto.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Interfaces
{
    public interface ICsvDataService
    {
        Task<int> RefreshDbWithNewCsvDataAsync(List<SalesRecordsModel> rows);
        Task<decimal> GetTotalRevenueOfProducts();
        Task<List<ProductResponse>> FetchProducts();
    }
}
