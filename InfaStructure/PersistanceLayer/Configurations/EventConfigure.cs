using DomainLayer.Models;
using DomainLayer.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistanceLayer.Configurations
{
    public class EventConfigure : IEntityTypeConfiguration<Event>

     {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .UseIdentityColumn();

            builder.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.Description)
                  .IsRequired()
                  .HasMaxLength(500);


            builder.Property(e => e.Location)
                  .IsRequired().HasMaxLength(100);

            builder.Property(e => e.DateTime)
                .HasDefaultValueSql("GETDATE()");
             
                builder.Property(e=>e.Status).HasConversion<string>()
                       .HasDefaultValue(Status.Scheduled);

            builder.HasOne(e=>e.Organizer).WithMany()
                .HasForeignKey(e=>e.OrganizerId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.Category).WithMany().
                HasForeignKey(e => e.CategoryId).
                OnDelete(DeleteBehavior.Cascade);

        }
    }
}

