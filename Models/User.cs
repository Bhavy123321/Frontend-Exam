namespace ClinicQueueWeb.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }
        public int? ClinicId { get; set; }
        public string ClinicName { get; set; }
        public string ClinicCode { get; set; }
        public DateTime? CreatedAt { get; set; }
    }

    public class UsersListResponse
    {
        public List<User> Value { get; set; }
        public int Count { get; set; }
    }
}
