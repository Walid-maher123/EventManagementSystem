using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DomainLayer.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistanceLayer.Configurations
{
    public class PaymentTransactionConfigure : IEntityTypeConfiguration<PaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
        {
            builder.ToTable("PaymentTransactions");
            builder.HasKey(pt => pt.Id);

            builder.Property(pt => pt.Id)
                   .UseIdentityColumn();

            builder.Property(pt => pt.Amount)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)");

            builder.Property(pt => pt.Status)
                    .HasConversion<string>()
                    .HasDefaultValue(PaymentStatus.Pending);

            builder.Property(pt => pt.TransactionDate)
                   .HasDefaultValueSql("GetDate()");

            builder.HasOne(pt => pt.User)
                   .WithMany()
                   .HasForeignKey(pt => pt.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pt => pt.Event)
                   .WithMany()
                   .HasForeignKey(pt => pt.EventId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
