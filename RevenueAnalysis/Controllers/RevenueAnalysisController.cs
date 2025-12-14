using Dto.Request;
using Dto.Response;
using Dto.Response.Common;
using Microsoft.AspNetCore.Mvc;
using RevenueAnalysis.Core.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace RevenueAnalysis.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class RevenueAnalysisController : ControllerBase
    {
        private readonly ILogger<RevenueAnalysisController> _logger;
        private readonly IUpdateDataService _updateDataService;
        public RevenueAnalysisController(ILogger<RevenueAnalysisController> logger, IUpdateDataService updateDataService)
        {
            _logger = logger;
            _updateDataService = updateDataService;
        }

        [HttpGet("findRevenue")]
        [ProducesResponseType(typeof(Success), 200)]
        [ProducesResponseType(typeof(Error), 400)]
        public async Task<IActionResult> TotalRevenue()
        {
            try
            {
                _logger.LogInformation("Calling external API");

                var response = await _updateDataService.GetTotalRevenue();
                return Ok(
                    new Success
                    {
                        Response = response.ToString()
                    }
                );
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

        [HttpGet("getProductList")]
        [ProducesResponseType(typeof(ProductResponse), 200)]
        [ProducesResponseType(typeof(Error), 400)]
        public async Task<IActionResult> GetProductList()
        {
            try
            {
                _logger.LogInformation("GetProductList API");

                var response = await _updateDataService.GetProductList();
                return Ok(response.Select(item =>
                    new ProductResponse
                    {
                        ProductId = item.ProductId,
                        ProductName = item.ProductName,
                        SaleDate = item.SaleDate,   
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity
                    }
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling GetRevenueList API");
                return BadRequest(
                    new Error()
                    {
                        Code = "400",
                        Message = ex.Message
                    }
                );
            }
        }

        [HttpGet("getProductById")]
        [ProducesResponseType(typeof(ProductResponse), 200)]
        [ProducesResponseType(typeof(Error), 400)]
        [ProducesResponseType(typeof(Error), 404)]
        public async Task<IActionResult> GetProductListById([FromQuery][Required] int id)
        {
            try
            {
                _logger.LogInformation("GetProductListById API");

                var response = await _updateDataService.GetProductListById(id);
                if(response == null)
                {
                    return NotFound(
                        new Error()
                        {
                            Code = "404",
                            Message = $"Product with ID {id} not found."
                        }
                    );
                }   
                return Ok(new ProductResponse
                    {
                        ProductId = response.ProductId,
                        ProductName = response.ProductName,
                        SaleDate = response.SaleDate,
                        UnitPrice = response.UnitPrice,
                        Quantity = response.Quantity
                    }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling GetProductListById API");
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
