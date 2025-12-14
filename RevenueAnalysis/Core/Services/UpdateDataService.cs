using CsvHelper;
using Data.Core;
using Data.Entities;
using Data.Interfaces;
using Dto.Request;
using Dto.Response;
using RevenueAnalysis.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RevenueAnalysis.Core.Services
{
    public class UpdateDataService : IUpdateDataService
    {
		private readonly ICsvDataService _csvDataService;
        private readonly ILogger<UpdateDataService> _logger;
        public UpdateDataService(ICsvDataService csvDataService, ILogger<UpdateDataService> logger)
        {
            _csvDataService = csvDataService;
            _logger = logger;
        }

        public async Task<int> UpdateCsvDataAsync(string csvFilePath)
        {
			try
			{
                _logger.LogInformation("Updating CSV data from file: {CsvFilePath}", csvFilePath);
                if (string.IsNullOrWhiteSpace(csvFilePath))
				{
                    _logger.LogError("CSV file path is null or empty.");
                    throw new ArgumentException("CSV file path cannot be null or empty.", nameof(csvFilePath));
                }

                using var reader = new StreamReader(csvFilePath);
                using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

                var rows = csv.GetRecords<SalesRecordsModel>().ToList();

                _logger.LogInformation("Read {RecordCount} records from CSV file.", rows.Count);

                var response = await _csvDataService.RefreshDbWithNewCsvDataAsync(rows);
                return response;
            }
			catch (Exception ex)
			{
                _logger.LogError(ex, "Error occurred while updating CSV data from file: {CsvFilePath}", csvFilePath);
                throw ex;
			}
        }

        public async Task<decimal> GetTotalRevenue()
        {
            try
            {
                var totalRevenue =  await _csvDataService.GetTotalRevenueOfProducts();
                return totalRevenue;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while calculating total revenue.");
                throw ex;
            }
        }

        public async Task<List<ProductResponse>> GetProductList()
        {
            try
            {
                var revenueList = await _csvDataService.FetchProducts();
                return revenueList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while get revenue list.");
                throw ex;
            }
        }

        public async Task<ProductResponse?> GetProductListById(int id)
        {
            try
            {
                var revenueList = await _csvDataService.FetchProducts();

                return revenueList.FirstOrDefault(item => item.ProductId == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while get revenue list.");
                throw ex;
            }
        }
    }
}
