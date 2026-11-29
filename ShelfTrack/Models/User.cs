using System.ComponentModel.DataAnnotations;

namespace ShelfTrack.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        [Required]
        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<CollectionItem> CollectionItems { get; set; } = new List<CollectionItem>();
    }
}
