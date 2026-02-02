using System.ComponentModel.DataAnnotations;

namespace SimpleWebApi.Models.UserModels
{
    public class RegisterUserRequest
    {
        public string Email { get; set; }
        [StringLength(20, MinimumLength = 12, ErrorMessage = "Password length must be between {2} and {1}.")]
        public string Password { get; set; }
    }
}
