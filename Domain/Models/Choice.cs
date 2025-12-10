namespace Domain.Models.ChoiceModule
{
    public class Choice
    {
        public int Id { get; set; }
        public bool IsCorrect { get; set; }
        public string Choicetext { get; set; } = default!;

        public Question question { get; set; } = null!;

        public int QuestionId { get; set; } // fk
    }
}