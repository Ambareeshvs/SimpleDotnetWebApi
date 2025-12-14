using CsvHelper;
using Data.Core;
using Data.Entities;
using Data.Interfaces;
using Dto.Request;
using Dto.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Data.Services
{
    public class CsvDataService : ICsvDataService
    {
        private readonly AppDbContext _dbContext;
        private readonly ILogger<CsvDataService> _logger;

        public CsvDataService(AppDbContext dbContext, ILogger<CsvDataService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<int> RefreshDbWithNewCsvDataAsync(List<SalesRecordsModel> rows)
        {
            try
            {
                _logger.LogInformation("Refreshing database with new CSV data. Number of records to process: {RecordCount}", rows.Count);
                var dbRows = rows.Select(rows => new SalesRecords
                {
                    ProductName = rows.ProductName,
                    SaleDate = rows.SaleDate,
                    UnitPrice = rows.UnitPrice,
                    Quantity = rows.Quantity
                }).ToList();

                _dbContext.SalesRecords.RemoveRange(_dbContext.SalesRecords);
                await _dbContext.SaveChangesAsync();

                _ = await _dbContext.Database.ExecuteSqlRawAsync("DBCC CHECKIDENT('SalesRecords', RESEED, 0)");

                await _dbContext.SalesRecords.AddRangeAsync(dbRows);
                await _dbContext.SaveChangesAsync();

                return dbRows.Count;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while refreshing database with new CSV data.");
                throw ex;
            }
        }

        public async Task<decimal> GetTotalRevenueOfProducts()
        {
            try
            {
                var totalRevenue = await (from record in _dbContext.SalesRecords
                                          select record.UnitPrice * record.Quantity
                                     ).SumAsync();
                return totalRevenue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calculating total revenue.");
                throw ex;
            }
        }

        public async Task<List<ProductResponse>> FetchProducts()
        {
            try
            {
                var revenueList = await (from record in _dbContext.SalesRecords
                                         select record).ToListAsync();
                var revList = revenueList.Select(r => new ProductResponse
                {
                    ProductId = r.ProductId,
                    ProductName = r.ProductName,
                    SaleDate = r.SaleDate,
                    UnitPrice = r.UnitPrice,
                    Quantity = r.Quantity
                }).ToList();
                return revList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calculating total revenue.");
                throw ex;
            }
        }
    }
}
