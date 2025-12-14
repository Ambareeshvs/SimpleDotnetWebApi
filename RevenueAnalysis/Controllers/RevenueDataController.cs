using Dto.Response;
using Dto.Response.Common;
using Microsoft.AspNetCore.Mvc;
using RevenueAnalysis.Core.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Threading.Tasks;

namespace RevenueAnalysis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RevenueDataController : ControllerBase
    {
        private readonly IUpdateDataService _updateDataService;
        private readonly ILogger<RevenueDataController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public RevenueDataController(IUpdateDataService updateDataService, ILogger<RevenueDataController> logger, IHttpClientFactory httpClientFactory)
        {
            _updateDataService = updateDataService;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("refresh")]
        [ProducesResponseType(typeof(Success),200)]
        [ProducesResponseType(typeof(Error),400)]
        public async Task<IActionResult> RefreshRevenueData([Required] string csvFilePath)
        {
            try
            {
                _logger.LogInformation("Starting revenue data refresh from CSV file: {CsvFilePath}", csvFilePath);
                var response = await _updateDataService.UpdateCsvDataAsync(csvFilePath);
                return Ok(new Success()
                {
                    Response = response.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while refreshing revenue data from CSV file: {CsvFilePath}", csvFilePath);
                return BadRequest(
                    new Error()
                    {
                        Code = "400",
                        Message = ex.Message
                    }
                );
            }
        }

        [HttpGet("client-api")]
        [ProducesResponseType(typeof(Success), 200)]
        [ProducesResponseType(typeof(Error), 400)]
        public async Task<IActionResult> ExternalDataCall()
        {
            try
            {
                _logger.LogInformation("Calling external API");

                var httpClient = _httpClientFactory.CreateClient();
                var response = await httpClient.GetAsync($"https://www.google.com");
                return Ok(new Success()
                {
                    Response = response.StatusCode.ToString()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling external API");
                return BadRequest(
                    new Error()
                    {
                        Code = "400",
                        Message = ex.Message
                    }
                );
            }
        }
    }
}
