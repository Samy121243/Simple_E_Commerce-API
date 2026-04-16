using System.ComponentModel.DataAnnotations;

namespace Api_Course2.DTO
{
    public class itemDTO
    {
        [MaxLength(100)]
        public string Name { get; set; }

        public double Price { get; set; }
        public string? Notes { get; set; }

        public IFormFile? Image { get; set; }

        public int CategoryId { get; set; }

    }
}
