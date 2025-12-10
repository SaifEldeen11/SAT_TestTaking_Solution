namespace Domain.Models
{
    public class Attempt
    {
        public int Id { get; set; }

        public string UserId { get; set; } = default!; 
        public ApplicationUser User { get; set; } = default!;

        public int ModuleId { get; set; }
        public Modules Module { get; set; } = default!;

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public int Score { get; set; }

        public ICollection<UserAnswers> UserAnswers { get; set; } = null!;
    }
}