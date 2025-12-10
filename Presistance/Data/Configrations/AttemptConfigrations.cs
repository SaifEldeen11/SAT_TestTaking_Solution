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
    internal class AttemptConfigrations:IEntityTypeConfiguration<Attempt>
    {
        public void Configure(EntityTypeBuilder<Attempt> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.StartTime).IsRequired();

            builder.Property(a => a.Score).IsRequired(false);

            builder.HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId);


            builder.HasOne(a => a.Module)
                .WithMany()
                .HasForeignKey(a => a.ModuleId);

            builder.HasMany(a => a.UserAnswers)
                .WithOne(ua => ua.Attempt)
                .HasForeignKey(ua => ua.AttemptId)
                .OnDelete(DeleteBehavior.Cascade);
        }

    }
}
