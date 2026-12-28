using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HR_MS.Domain.Entities;

namespace HR_MS.Infrastructure.Configuration
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            // Table name
            builder.ToTable("Departments");

            // Primary key
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Id)
                .ValueGeneratedOnAdd();

            // Department name
            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasIndex(d => d.Name)
                .IsUnique();

            // Department code
            builder.Property(d => d.Code)
                .IsRequired()
                .HasMaxLength(20);

            // Unique department code
            builder.HasIndex(d => d.Code)
                .IsUnique();

            // Department description
            builder.Property(d => d.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            // Active status
            builder.Property(d => d.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            // Creation timestamp
            builder.Property(d => d.CreatedAt)
                .IsRequired()
                .HasColumnType("datetimeoffset");

            // Modification timestamp
            builder.Property(d => d.UpdatedAt)
                .HasColumnType("datetimeoffset")
                .IsRequired(false);
        }
        }
}
