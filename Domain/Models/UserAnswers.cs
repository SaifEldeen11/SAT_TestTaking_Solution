using Domain.Models.ChoiceModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class UserAnswers
    {
        public int Id { get; set; }

        public int AttemptId { get; set; } = default!;
        public Attempt  Attempt { get; set; } = default!;
        public Question Question { get; set; } = default!;
        public int QuestionId { get; set; } = default!;

        public string Answer { get; set; } = default!;

        public int ChoiceId { get; set; }
        public Choice Choice { get; set; } = default!;




    }
}
