using System.ComponentModel.DataAnnotations;

namespace Error_Handling_Task.Models
{
    public class Items
    {

        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
