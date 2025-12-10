using Domain.Models;
using Domain.Models.ChoiceModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Presistance.Data.Configrations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.Context
{
    internal class TestTakingDbContext: DbContext
    {
       public DbSet<Exam> Exams { get; set; } 
       public DbSet<Modules> Modules { get; set; }
       public DbSet<Question> Questions { get; set; }
       public DbSet<Attempt> Attempts { get; set; }
       public DbSet<ApplicationUser> Users { get; set; }
       public DbSet<UserAnswers> UserAnswers { get; set; }
       public DbSet<Choice> Choices { get; set; }


        public TestTakingDbContext(DbContextOptions<TestTakingDbContext> options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
