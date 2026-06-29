using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookStore.Persistence.Configurations
{
    public class OtpLogConfiguration : IEntityTypeConfiguration<OtpLog>
    {
        public void Configure(EntityTypeBuilder<OtpLog> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.HasOne(o => o.Customer)
                .WithMany(c => c.OtpLogs)
                .HasForeignKey(o => o.CustomerId);
        }
    }
}
