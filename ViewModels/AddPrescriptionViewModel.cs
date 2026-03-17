using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ClinicQueueWeb.ViewModels
{
    public class AddPrescriptionViewModel
    {
        public List<PrescriptionMedicineViewModel> Medicines { get; set; } = new List<PrescriptionMedicineViewModel>();
        public string Notes { get; set; }
    }

    public class PrescriptionMedicineViewModel
    {
        [Required(ErrorMessage = "Medicine name is required.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Dosage is required.")]
        public string Dosage { get; set; }

        [Required(ErrorMessage = "Duration is required.")]
        public string Duration { get; set; }
    }
}
