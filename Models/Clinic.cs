namespace ClinicQueueWeb.Models
{
    public class Clinic
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Code { get; set; } = null!;
    }
}
