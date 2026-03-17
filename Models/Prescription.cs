using System;
using System.Collections.Generic;

namespace ClinicQueueWeb.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int DoctorId { get; set; }
        public int PatientId { get; set; }
        public List<PrescriptionMedicine> Medicines { get; set; } = new List<PrescriptionMedicine>();
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PrescriptionMedicine
    {
        public string Name { get; set; }
        public string Dosage { get; set; }
        public string Duration { get; set; }
    }
}
