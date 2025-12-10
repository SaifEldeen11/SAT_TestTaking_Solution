using Domain.Models.ChoiceModule;

namespace Domain.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = default!;

        public Modules module { get; set; } = null!;
        public int ModuleId { get; set; } // fk

        public ICollection<Choice> Choices = [];
    }
}