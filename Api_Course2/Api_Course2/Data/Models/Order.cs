using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Api_Course2.Data.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; }

        //[JsonIgnore]
        //[IgnoreDataMember]// ال 2 Attribute دى طريقه من الطرق بس مش الافضل
        public virtual ICollection<OrderItem>? OrdersItems { get; set; }
    }
}
