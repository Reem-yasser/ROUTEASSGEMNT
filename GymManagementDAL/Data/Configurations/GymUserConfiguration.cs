using GYMMANGMENTDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYMMANGMENTDAL.Data.Configurations
{
    // Commen Configuration for both member and trainer  only porperty from GYMUSER
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("Varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Email)
                .HasColumnType("Varchar")
                .HasMaxLength(100);

            builder.Property(x => x.Phone)
           .HasColumnType("Varchar")
           .HasMaxLength(11);

            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("GymUserVaildEmailCheck", "Email Like'_%@_%._%'");
                Tb.HasCheckConstraint("GymUserVaildPhoneCheck", "Phone Like'01%' and Phone Not like '%[^0-9]%'");
            });

            builder.HasIndex(x => x.Email).IsUnique();

            builder.HasIndex(x => x.Phone).IsUnique();

            builder.OwnsOne(a => a.Address, AddressBuilder =>
            {
                AddressBuilder.Property(a => a.Street)
                .HasColumnName("Street")
                .HasColumnType("Varchar")
                .HasMaxLength(30);

                AddressBuilder.Property(a => a.City)
               .HasColumnName("City")
               .HasColumnType("Varchar")
               .HasMaxLength(30);

                AddressBuilder.Property(a => a.BuildingNumber)
               .HasColumnName("BuildingNumber");
            });


        }
    }
}
