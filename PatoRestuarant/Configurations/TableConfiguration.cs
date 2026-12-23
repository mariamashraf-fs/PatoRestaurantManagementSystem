
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Configurations
{
    public class TableConfiguration : IEntityTypeConfiguration<Table>
    {
        public void Configure(EntityTypeBuilder<Table> builder)
        {
            builder.HasKey(t => t.Id);

            builder.HasData(
                new Table { Id = 1, TableNumber = "T-01", Capacity = 2, LocationArea = "Main Hall", IsActive = true },
                new Table { Id = 2, TableNumber = "T-02", Capacity = 2, LocationArea = "Main Hall", IsActive = true },
                new Table { Id = 3, TableNumber = "T-03", Capacity = 2, LocationArea = "Main Hall", IsActive = true },
                new Table { Id = 4, TableNumber = "T-04", Capacity = 4, LocationArea = "Main Hall", IsActive = true },
                new Table { Id = 5, TableNumber = "T-05", Capacity = 4, LocationArea = "Main Hall", IsActive = true },
                new Table { Id = 6, TableNumber = "T-06", Capacity = 4, LocationArea = "Window View", IsActive = true },
                new Table { Id = 7, TableNumber = "T-07", Capacity = 4, LocationArea = "Window View", IsActive = true },
                new Table { Id = 8, TableNumber = "T-08", Capacity = 6, LocationArea = "Window View", IsActive = true },
                new Table { Id = 9, TableNumber = "T-09", Capacity = 6, LocationArea = "Window View", IsActive = true },
                new Table { Id = 10, TableNumber = "T-10", Capacity = 8, LocationArea = "Family Corner", IsActive = true },
                new Table { Id = 11, TableNumber = "T-11", Capacity = 8, LocationArea = "Family Corner", IsActive = true },
                new Table { Id = 12, TableNumber = "T-12", Capacity = 10, LocationArea = "Family Corner", IsActive = true },
                new Table { Id = 13, TableNumber = "T-13", Capacity = 2, LocationArea = "Outdoor Terrace", IsActive = true },
                new Table { Id = 14, TableNumber = "T-14", Capacity = 2, LocationArea = "Outdoor Terrace", IsActive = true },
                new Table { Id = 15, TableNumber = "T-15", Capacity = 4, LocationArea = "Outdoor Terrace", IsActive = true },
                new Table { Id = 16, TableNumber = "T-16", Capacity = 4, LocationArea = "Outdoor Terrace", IsActive = true },
                new Table { Id = 17, TableNumber = "T-17", Capacity = 6, LocationArea = "Outdoor Garden", IsActive = true },
                new Table { Id = 18, TableNumber = "T-18", Capacity = 6, LocationArea = "Outdoor Garden", IsActive = true },
                new Table { Id = 19, TableNumber = "T-19", Capacity = 8, LocationArea = "Outdoor Garden", IsActive = true },
                new Table { Id = 20, TableNumber = "T-20", Capacity = 8, LocationArea = "Outdoor Garden", IsActive = true },
                new Table { Id = 21, TableNumber = "VIP-01", Capacity = 6, LocationArea = "VIP Lounge", IsActive = true },
                new Table { Id = 22, TableNumber = "VIP-02", Capacity = 6, LocationArea = "VIP Lounge", IsActive = true },
                new Table { Id = 23, TableNumber = "VIP-03", Capacity = 10, LocationArea = "VIP Lounge", IsActive = true },
                new Table { Id = 24, TableNumber = "VIP-04", Capacity = 12, LocationArea = "VIP Lounge", IsActive = true },
                new Table { Id = 25, TableNumber = "VIP-05", Capacity = 15, LocationArea = "VIP Lounge", IsActive = true },
                new Table { Id = 26, TableNumber = "T-21", Capacity = 2, LocationArea = "Bar Lounge", IsActive = true },
                new Table { Id = 27, TableNumber = "T-22", Capacity = 2, LocationArea = "Bar Lounge", IsActive = true },
                new Table { Id = 28, TableNumber = "T-23", Capacity = 4, LocationArea = "Bar Lounge", IsActive = true },
                new Table { Id = 29, TableNumber = "T-24", Capacity = 4, LocationArea = "Roof Garden", IsActive = true },
                new Table { Id = 30, TableNumber = "T-25", Capacity = 6, LocationArea = "Roof Garden", IsActive = true }
            );

        }

    }
}
