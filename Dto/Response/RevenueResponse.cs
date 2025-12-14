
namespace Dto.Response
{
    public class ProductResponse
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
