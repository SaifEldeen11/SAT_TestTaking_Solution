namespace Domain.Models
{
    public class Modules
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Order { get; set; }

        public Exam exam { get; set; } = null!;

        public int ExamId { get; set; } // fk


        public ICollection<Question> Questions = [];
        public ICollection<Attempt> Attempts { get; set; } = [];


    }
}