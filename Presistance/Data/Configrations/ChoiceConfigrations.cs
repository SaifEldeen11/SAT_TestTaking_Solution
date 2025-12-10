using Domain.Models.ChoiceModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presistance.Data.Configrations
{
    internal class ChoiceConfigrations : IEntityTypeConfiguration<Choice>
    {
        public void Configure(EntityTypeBuilder<Choice> builder)
        {
            builder.ToTable("Choices");

            builder.HasKey(c => c.Id);


            builder.Property(c => c.Choicetext)
                   .IsRequired()
                   .HasMaxLength(300);

            builder.Property(c => c.IsCorrect)
                   .IsRequired();


        }
    }
}
