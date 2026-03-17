using System;

namespace ClinicQueueWeb.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int? DoctorId { get; set; }
        public string DoctorName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public QueueEntry QueueEntry { get; set; }
        
        // These may be null depending on status
        public Prescription Prescription { get; set; }
        public Report Report { get; set; }
    }

    public class QueueEntry
    {
        public int Id { get; set; }
        public int TokenNumber { get; set; }
        public string Status { get; set; }
        public string QueueDate { get; set; }
        public int AppointmentId { get; set; }
    }
}
