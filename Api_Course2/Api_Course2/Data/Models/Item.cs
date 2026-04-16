using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Api_Course2.Data.Models
{
    public class Item
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public double Price { get; set; }

        public string? Notes { get; set; }

        public byte[]? Image { get; set; }


        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]
        public virtual Category? Category { get; set; }

        [JsonIgnore]
        [IgnoreDataMember]

        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}