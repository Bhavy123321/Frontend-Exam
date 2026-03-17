namespace ClinicQueueWeb.Models
{
    public class ClinicInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int UserCount { get; set; }
        public int AppointmentCount { get; set; }
        public int QueueCount { get; set; }
    }
}
