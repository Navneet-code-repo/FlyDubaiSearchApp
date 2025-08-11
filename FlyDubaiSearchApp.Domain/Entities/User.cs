using System.ComponentModel.DataAnnotations;

namespace FlyDubaiSearchApp.DomainModel.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        public string AccessToken { get; set; }
    }

}
