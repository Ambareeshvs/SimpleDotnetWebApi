using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dto.Request
{
    public class SalesRecordsModel
    {
        public string ProductName { get; set; } = string.Empty;
        public DateTime SaleDate { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
