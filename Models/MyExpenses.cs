using System.ComponentModel.DataAnnotations;

namespace MyExpenses.Models
{
    public class Expenses
    {
        public int id { get; set; }
        public decimal price { get; set; }

        [Required]
        public string? description { get; set; }

    }
}
