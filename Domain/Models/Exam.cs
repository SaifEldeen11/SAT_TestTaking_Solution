using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Exam
    {
        public int Id { get; set; }
        public string Title { get; set; } = default!; // Dec 2024 A

        public int DurationInMinutes { get; set; } // 32 min

        public int TotalQuestions { get; set; } // 27

        public ICollection<Modules> Module { get; set; } = new List<Modules>();
    }
}
