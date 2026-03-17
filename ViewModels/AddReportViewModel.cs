using System.ComponentModel.DataAnnotations;

namespace ClinicQueueWeb.ViewModels
{
    public class AddReportViewModel
    {
        [Required(ErrorMessage = "Diagnosis is required.")]
        public string Diagnosis { get; set; }

        public string TestRecommended { get; set; }

        public string Remarks { get; set; }
    }
}
