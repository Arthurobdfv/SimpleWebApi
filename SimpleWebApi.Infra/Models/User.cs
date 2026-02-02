namespace SimpleWebApi.Infra.Models
{
    public class User
    {
        public int Id { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; }
    }
}
