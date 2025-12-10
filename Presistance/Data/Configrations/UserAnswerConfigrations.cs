using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.Configrations
{
    internal class UserAnswerConfigrations : IEntityTypeConfiguration<UserAnswers>
    {
        public void Configure(EntityTypeBuilder<UserAnswers> builder)
        {
            builder.ToTable("UserAnswers");

            builder.HasKey(ua => ua.Id);

            builder.HasOne(ua => ua.Question)
                   .WithMany()
                   .HasForeignKey(ua => ua.QuestionId);

            builder.HasOne(ua => ua.Choice)
                   .WithMany()
                   .HasForeignKey(ua => ua.ChoiceId);
        }
    }
}
