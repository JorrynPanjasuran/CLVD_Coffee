using System.ComponentModel.DataAnnotations;

namespace CoffeeQueueApp.Models
{
    public class CoffeeOrder
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        [StringLength(50)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Drink { get; set; } = "Latte";

        //size
        //milk option 
        //sugar
        //status of order (pending, in progress
        //date created

    }
}