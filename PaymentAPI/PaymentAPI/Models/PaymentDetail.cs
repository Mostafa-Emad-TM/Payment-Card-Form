using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaymentAPI.Models
{
    public class PaymentDetail
    {
        [Key]
        public int PaymentDetailId { get; set; }
        [Column(TypeName = "nvarchar(100)")]
        public string CardOnerName { get; set; } = "";
        [Column(TypeName = "nvarchar(16)")]
        public string CardNamber { get; set; } = "";
        [Column(TypeName = "nvarchar(5)")]
        //mm/yy
        public string ExpriationDate { get; set; } = "";
        [Column(TypeName = "nvarchar(3)")]
        public string SecurityCode { get; set; } = "";
    }
}
