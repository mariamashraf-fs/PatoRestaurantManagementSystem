using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Salary).HasPrecision(18, 2);


            builder.HasData(
                new Employee { Id = 1, FullName = "Admin Pato", JobTitle = "General Manager", Salary = 25000, HireDate = new DateTime(2025, 1, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 2, FullName = "Kareem Youssef", JobTitle = "Head Chef", Salary = 18000, HireDate = new DateTime(2025, 1, 10), Shift = "Morning", IsActive = true },
                new Employee { Id = 3, FullName = "Mona Ibrahim", JobTitle = "Head Waiter", Salary = 9000, HireDate = new DateTime(2025, 2, 1), Shift = "Evening", IsActive = true },
                new Employee { Id = 4, FullName = "Hassan Tarek", JobTitle = "Sous Chef", Salary = 12000, HireDate = new DateTime(2025, 2, 15), Shift = "Evening", IsActive = true },
                new Employee { Id = 5, FullName = "Rania Nabil", JobTitle = "Receptionist", Salary = 8000, HireDate = new DateTime(2025, 3, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 6, FullName = "Eslam Mahmoud", JobTitle = "Pastry Chef", Salary = 11000, HireDate = new DateTime(2025, 3, 10), Shift = "Morning", IsActive = true },
                new Employee { Id = 7, FullName = "Dalia Fouad", JobTitle = "Accountant", Salary = 10000, HireDate = new DateTime(2025, 4, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 8, FullName = "Mostafa Ali", JobTitle = "Barista", Salary = 7500, HireDate = new DateTime(2025, 4, 15), Shift = "Evening", IsActive = true },
                new Employee { Id = 9, FullName = "Aya Hassan", JobTitle = "Waitress", Salary = 6500, HireDate = new DateTime(2025, 5, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 10, FullName = "Yasser Omar", JobTitle = "Cleaner Lead", Salary = 5500, HireDate = new DateTime(2025, 5, 10), Shift = "Night", IsActive = true },
                new Employee { Id = 11, FullName = "Gamal Taha", JobTitle = "Grill Chef", Salary = 13000, HireDate = new DateTime(2025, 6, 1), Shift = "Evening", IsActive = true },
                new Employee { Id = 12, FullName = "Soha Rabie", JobTitle = "Hostess", Salary = 7000, HireDate = new DateTime(2025, 6, 15), Shift = "Evening", IsActive = true },
                new Employee { Id = 13, FullName = "Adel Badr", JobTitle = "Waiter", Salary = 6500, HireDate = new DateTime(2025, 7, 1), Shift = "Night", IsActive = true },
                new Employee { Id = 14, FullName = "Marwa Zaki", JobTitle = "Cashier", Salary = 7500, HireDate = new DateTime(2025, 7, 15), Shift = "Morning", IsActive = true },
                new Employee { Id = 15, FullName = "Fady Samir", JobTitle = "Kitchen Assistant", Salary = 5000, HireDate = new DateTime(2025, 8, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 16, FullName = "Noha Lotfy", JobTitle = "Waitress", Salary = 6500, HireDate = new DateTime(2025, 8, 15), Shift = "Evening", IsActive = true },
                new Employee { Id = 17, FullName = "Walid Nasr", JobTitle = "Security", Salary = 6000, HireDate = new DateTime(2025, 9, 1), Shift = "Night", IsActive = true },
                new Employee { Id = 18, FullName = "Bassem Essam", JobTitle = "Valet Driver", Salary = 5500, HireDate = new DateTime(2025, 9, 15), Shift = "Evening", IsActive = true },
                new Employee { Id = 19, FullName = "Laila Kamel", JobTitle = "Marketing Specialist", Salary = 11000, HireDate = new DateTime(2025, 10, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 20, FullName = "Hazem Refaat", JobTitle = "Beverage Manager", Salary = 14000, HireDate = new DateTime(2025, 10, 15), Shift = "Evening", IsActive = true },
                new Employee { Id = 21, FullName = "Tarek Shoukry", JobTitle = "Inventory Officer", Salary = 8500, HireDate = new DateTime(2025, 11, 1), Shift = "Morning", IsActive = true },
                new Employee { Id = 22, FullName = "Ghada Anwer", JobTitle = "Waitress", Salary = 6500, HireDate = new DateTime(2025, 11, 15), Shift = "Morning", IsActive = true },
                new Employee { Id = 23, FullName = "Ibrahim Hilal", JobTitle = "Dishwasher", Salary = 4500, HireDate = new DateTime(2025, 12, 1), Shift = "Evening", IsActive = true },
                new Employee { Id = 24, FullName = "Mayar Reda", JobTitle = "HR Specialist", Salary = 10500, HireDate = new DateTime(2025, 12, 15), Shift = "Morning", IsActive = true },
                new Employee { Id = 25, FullName = "Rami Hosny", JobTitle = "Line Cook", Salary = 8000, HireDate = new DateTime(2026, 1, 1), Shift = "Evening", IsActive = true },
                new Employee { Id = 26, FullName = "Somaya Fathy", JobTitle = "Cleaner", Salary = 4500, HireDate = new DateTime(2026, 1, 15), Shift = "Morning", IsActive = true },
                new Employee { Id = 27, FullName = "Ziad Hamed", JobTitle = "Delivery Driver", Salary = 5500, HireDate = new DateTime(2026, 2, 1), Shift = "Evening", IsActive = true },
                new Employee { Id = 28, FullName = "Eman Sabry", JobTitle = "Assistant Manager", Salary = 16000, HireDate = new DateTime(2026, 2, 15), Shift = "Morning", IsActive = true },
                new Employee { Id = 29, FullName = "Othman Mansour", JobTitle = "Baker", Salary = 9000, HireDate = new DateTime(2026, 3, 1), Shift = "Night", IsActive = true },
                new Employee { Id = 30, FullName = "Karim Farouk", JobTitle = "Sommelier", Salary = 12000, HireDate = new DateTime(2026, 3, 15), Shift = "Evening", IsActive = true }
            );
        }
    }
}
