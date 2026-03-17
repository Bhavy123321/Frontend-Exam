namespace ClinicQueueWeb.Models
{
    public class QueueItem
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; }
        public int TokenNumber { get; set; }
        public string Status { get; set; }
        public string QueueDate { get; set; }
    }
}
