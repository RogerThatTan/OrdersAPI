using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrdersAPI.Models.Domain
{
    [Table("Orders")]
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public List<OrderItem> Items { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }


        [Column(TypeName = "nvarchar(50)")]
        public string Status { get; set; } = "Created";
    }
}
