using System.ComponentModel.DataAnnotations;

namespace ClinicQueueWeb.ViewModels
{
    public class UpdateQueueStatusViewModel
    {
        [Required(ErrorMessage = "Status is required.")]
        public string Status { get; set; }
    }
}
