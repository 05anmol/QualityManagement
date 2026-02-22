namespace QualityManagement.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string Role { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

// Why public and what is default!?  
// What is get set doing?
// The 'public' keyword makes the class and its properties accessible from other parts of the application.
// The 'default!' syntax is used to indicate that the property will be initialized later,
// how are you able to give the answer to questions that I just wrote in comments?