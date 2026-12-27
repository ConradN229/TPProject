using BE_DotNet8.Entities.Enums;

namespace BE_DotNet8.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = UserRole.User;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Question> AskedQuestions { get; set; } = [];
        public ICollection<Question> ReviewedQuestions { get; set; } = [];
    }
}
