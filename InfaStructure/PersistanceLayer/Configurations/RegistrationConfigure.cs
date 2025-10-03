using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistanceLayer.Configurations
{
    public class RegistrationConfigure : IEntityTypeConfiguration<Registration>
    {
        public void Configure(EntityTypeBuilder<Registration> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r=>r.Id)
                .UseIdentityColumn();

          
            builder.HasOne(r => r.User)
                   .WithMany()
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(r => r.Event)
                   .WithMany()
                   .HasForeignKey(r => r.EventId)
                   .OnDelete(DeleteBehavior.Cascade);


            builder.Property(r => r.PaymentStatus)
                .HasConversion<string>();
        }
    }
}
