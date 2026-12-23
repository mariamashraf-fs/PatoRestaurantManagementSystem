
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(u => u.Id);

            builder.Property(u => u.FullName).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(150);

          



            builder.HasData(
                new User { Id = 1, FullName = "Admin Pato", Email = "admin@patorestaurant.com", PasswordHash = "admin123", PhoneNumber = "01000000001", Role = "Admin", CreatedAt = new DateTime(2026, 1, 1), ConcurrencyStamp = "00000000-0000-0000-0000-000000000001" },
                new User { Id = 2, FullName = "Kareem Youssef", Email = "kareem.y@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000002", Role = "Employee", CreatedAt = new DateTime(2026, 1, 2), ConcurrencyStamp = "00000000-0000-0000-0000-000000000002" },
                new User { Id = 3, FullName = "Mona Ibrahim", Email = "mona.i@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000003", Role = "Employee", CreatedAt = new DateTime(2026, 1, 3), ConcurrencyStamp = "00000000-0000-0000-0000-000000000003" },
                new User { Id = 4, FullName = "Hassan Tarek", Email = "hassan.t@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000004", Role = "Employee", CreatedAt = new DateTime(2026, 1, 4), ConcurrencyStamp = "00000000-0000-0000-0000-000000000004" },
                new User { Id = 5, FullName = "Rania Nabil", Email = "rania.n@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000005", Role = "Employee", CreatedAt = new DateTime(2026, 1, 5), ConcurrencyStamp = "00000000-0000-0000-0000-000000000005" },
                new User { Id = 6, FullName = "Eslam Mahmoud", Email = "eslam.m@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000006", Role = "Employee", CreatedAt = new DateTime(2026, 1, 6), ConcurrencyStamp = "00000000-0000-0000-0000-000000000006" },
                new User { Id = 7, FullName = "Dalia Fouad", Email = "dalia.f@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000007", Role = "Employee", CreatedAt = new DateTime(2026, 1, 7), ConcurrencyStamp = "00000000-0000-0000-0000-000000000007" },
                new User { Id = 8, FullName = "Mostafa Ali", Email = "mostafa.a@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000008", Role = "Employee", CreatedAt = new DateTime(2026, 1, 8), ConcurrencyStamp = "00000000-0000-0000-0000-000000000008" },
                new User { Id = 9, FullName = "Aya Hassan", Email = "aya.h@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000009", Role = "Employee", CreatedAt = new DateTime(2026, 1, 9), ConcurrencyStamp = "00000000-0000-0000-0000-000000000009" },
                new User { Id = 10, FullName = "Yasser Omar", Email = "yasser.o@patorestaurant.com", PasswordHash = "emp123", PhoneNumber = "01000000010", Role = "Employee", CreatedAt = new DateTime(2026, 1, 10), ConcurrencyStamp = "00000000-0000-0000-0000-000000000010" },
                new User { Id = 11, FullName = "Sarah Ahmed", Email = "sarah.ahmed@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000011", Role = "Customer", CreatedAt = new DateTime(2026, 1, 11), ConcurrencyStamp = "00000000-0000-0000-0000-000000000011" },
                new User { Id = 12, FullName = "Mohamed Ali", Email = "m.ali@yahoo.com", PasswordHash = "user123", PhoneNumber = "01110000012", Role = "Customer", CreatedAt = new DateTime(2026, 1, 12), ConcurrencyStamp = "00000000-0000-0000-0000-000000000012" },
                new User { Id = 13, FullName = "Omar Hassan", Email = "omar.h@outlook.com", PasswordHash = "user123", PhoneNumber = "01110000013", Role = "Customer", CreatedAt = new DateTime(2026, 1, 13), ConcurrencyStamp = "00000000-0000-0000-0000-000000000013" },
                new User { Id = 14, FullName = "Nour Mahmoud", Email = "nour.m@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000014", Role = "Customer", CreatedAt = new DateTime(2026, 1, 14), ConcurrencyStamp = "00000000-0000-0000-0000-000000000014" },
                new User { Id = 15, FullName = "Tarek Zaki", Email = "tarek.z@yahoo.com", PasswordHash = "user123", PhoneNumber = "01110000015", Role = "Customer", CreatedAt = new DateTime(2026, 1, 15), ConcurrencyStamp = "00000000-0000-0000-0000-000000000015" },
                new User { Id = 16, FullName = "Amr Khaled", Email = "amr.k@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000016", Role = "Customer", CreatedAt = new DateTime(2026, 1, 16), ConcurrencyStamp = "00000000-0000-0000-0000-000000000016" },
                new User { Id = 17, FullName = "Dalia Mostafa", Email = "dalia.m@outlook.com", PasswordHash = "user123", PhoneNumber = "01110000017", Role = "Customer", CreatedAt = new DateTime(2026, 1, 17), ConcurrencyStamp = "00000000-0000-0000-0000-000000000017" },
                new User { Id = 18, FullName = "Ahmed Zaki", Email = "ahmed.z@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000018", Role = "Customer", CreatedAt = new DateTime(2026, 1, 18), ConcurrencyStamp = "00000000-0000-0000-0000-000000000018" },
                new User { Id = 19, FullName = "Yasmine Said", Email = "yasmine.s@yahoo.com", PasswordHash = "user123", PhoneNumber = "01110000019", Role = "Customer", CreatedAt = new DateTime(2026, 1, 19), ConcurrencyStamp = "00000000-0000-0000-0000-000000000019" },
                new User { Id = 20, FullName = "Hany Sameh", Email = "hany.s@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000020", Role = "Customer", CreatedAt = new DateTime(2026, 1, 20), ConcurrencyStamp = "00000000-0000-0000-0000-000000000020" },
                new User { Id = 21, FullName = "Eman Khaled", Email = "eman.k@outlook.com", PasswordHash = "user123", PhoneNumber = "01110000021", Role = "Customer", CreatedAt = new DateTime(2026, 1, 21), ConcurrencyStamp = "00000000-0000-0000-0000-000000000021" },
                new User { Id = 22, FullName = "Samy Reda", Email = "samy.r@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000022", Role = "Customer", CreatedAt = new DateTime(2026, 1, 22), ConcurrencyStamp = "00000000-0000-0000-0000-000000000022" },
                new User { Id = 23, FullName = "Salma Sherif", Email = "salma.s@yahoo.com", PasswordHash = "user123", PhoneNumber = "01110000023", Role = "Customer", CreatedAt = new DateTime(2026, 1, 23), ConcurrencyStamp = "00000000-0000-0000-0000-000000000023" },
                new User { Id = 24, FullName = "Wael Magdy", Email = "wael.m@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000024", Role = "Customer", CreatedAt = new DateTime(2026, 1, 24), ConcurrencyStamp = "00000000-0000-0000-0000-000000000024" },
                new User { Id = 25, FullName = "Nevin Gamal", Email = "nevin.g@outlook.com", PasswordHash = "user123", PhoneNumber = "01110000025", Role = "Customer", CreatedAt = new DateTime(2026, 1, 25), ConcurrencyStamp = "00000000-0000-0000-0000-000000000025" },
                new User { Id = 26, FullName = "Khaled Said", Email = "khaled.s@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000026", Role = "Customer", CreatedAt = new DateTime(2026, 1, 26), ConcurrencyStamp = "00000000-0000-0000-0000-000000000026" },
                new User { Id = 27, FullName = "Reem Adel", Email = "reem.a@yahoo.com", PasswordHash = "user123", PhoneNumber = "01110000027", Role = "Customer", CreatedAt = new DateTime(2026, 1, 27), ConcurrencyStamp = "00000000-0000-0000-0000-000000000027" },
                new User { Id = 28, FullName = "Sherif Hamdy", Email = "sherif.h@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000028", Role = "Customer", CreatedAt = new DateTime(2026, 1, 28), ConcurrencyStamp = "00000000-0000-0000-0000-000000000028" },
                new User { Id = 29, FullName = "Heba Mahmoud", Email = "heba.m@outlook.com", PasswordHash = "user123", PhoneNumber = "01110000029", Role = "Customer", CreatedAt = new DateTime(2026, 1, 29), ConcurrencyStamp = "00000000-0000-0000-0000-000000000029" },
                new User { Id = 30, FullName = "Mahmoud Hassan", Email = "mahmoud.h@gmail.com", PasswordHash = "user123", PhoneNumber = "01110000030", Role = "Customer", CreatedAt = new DateTime(2026, 1, 30), ConcurrencyStamp = "00000000-0000-0000-0000-000000000030" }
            );
        }
    }
}
