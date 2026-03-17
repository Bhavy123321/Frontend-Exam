using System.ComponentModel.DataAnnotations;

namespace ClinicQueueWeb.ViewModels
{
    public class BookAppointmentViewModel
    {
        [Required(ErrorMessage = "Date is required.")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Time slot is required.")]
        public string TimeSlot { get; set; }

        public string Description { get; set; }
    }
}
