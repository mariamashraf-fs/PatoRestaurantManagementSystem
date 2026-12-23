using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.HasKey(r => r.Id);

            builder.HasOne(r => r.User)
                   .WithMany(u => u.Reviews)
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasData(
                new Review { Id = 1, UserId = 11, CustomerName = "Sarah Ahmed", Rating = 5, Comment = "Exceptional steak and atmosphere! Highly recommended.", ReviewDate = new DateTime(2026, 8, 1), IsApproved = true },
                new Review { Id = 2, UserId = 12, CustomerName = "Mohamed Ali", Rating = 4, Comment = "Great food, but waiting time was a bit long.", ReviewDate = new DateTime(2026, 8, 2), IsApproved = true },
                new Review { Id = 3, UserId = 13, CustomerName = "Omar Hassan", Rating = 5, Comment = "The molten cake is out of this world!", ReviewDate = new DateTime(2026, 8, 3), IsApproved = true },
                new Review { Id = 4, UserId = 14, CustomerName = "Nour Mahmoud", Rating = 5, Comment = "Best Italian restaurant in town!", ReviewDate = new DateTime(2026, 8, 4), IsApproved = true },
                new Review { Id = 5, UserId = 15, CustomerName = "Tarek Zaki", Rating = 3, Comment = "Food was warm, not hot.", ReviewDate = new DateTime(2026, 8, 5), IsApproved = true },
                new Review { Id = 6, UserId = 16, CustomerName = "Amr Khaled", Rating = 5, Comment = "Friendly staff and clean environment.", ReviewDate = new DateTime(2026, 8, 6), IsApproved = true },
                new Review { Id = 7, UserId = 17, CustomerName = "Dalia Mostafa", Rating = 5, Comment = "Loved the outdoor garden seating!", ReviewDate = new DateTime(2026, 8, 7), IsApproved = true },
                new Review { Id = 8, UserId = 18, CustomerName = "Ahmed Zaki", Rating = 4, Comment = "Pizza crust was super crispy and fresh.", ReviewDate = new DateTime(2026, 8, 8), IsApproved = true },
                new Review { Id = 9, UserId = 19, CustomerName = "Yasmine Said", Rating = 5, Comment = "Passion fruit mojito was very refreshing.", ReviewDate = new DateTime(2026, 8, 9), IsApproved = true },
                new Review { Id = 10, UserId = 20, CustomerName = "Hany Sameh", Rating = 2, Comment = "Table placement was too noisy.", ReviewDate = new DateTime(2026, 8, 10), IsApproved = false },
                new Review { Id = 11, UserId = 21, CustomerName = "Eman Khaled", Rating = 5, Comment = "Fettuccine alfredo sauce was creamy perfection.", ReviewDate = new DateTime(2026, 8, 11), IsApproved = true },
                new Review { Id = 12, UserId = 22, CustomerName = "Samy Reda", Rating = 4, Comment = "Good portion size for price.", ReviewDate = new DateTime(2026, 8, 12), IsApproved = true },
                new Review { Id = 13, UserId = 23, CustomerName = "Salma Sherif", Rating = 5, Comment = "Celebrated my birthday here, amazing experience!", ReviewDate = new DateTime(2026, 8, 13), IsApproved = true },
                new Review { Id = 14, UserId = 24, CustomerName = "Wael Magdy", Rating = 5, Comment = "Ribeye steak cooked exactly to medium rare.", ReviewDate = new DateTime(2026, 8, 14), IsApproved = true },
                new Review { Id = 15, UserId = 25, CustomerName = "Nevin Gamal", Rating = 4, Comment = "Tiramisu tasted very authentic.", ReviewDate = new DateTime(2026, 8, 15), IsApproved = true },
                new Review { Id = 16, UserId = 26, CustomerName = "Khaled Said", Rating = 5, Comment = "Roof garden view at night is gorgeous.", ReviewDate = new DateTime(2026, 8, 16), IsApproved = true },
                new Review { Id = 17, UserId = 27, CustomerName = "Reem Adel", Rating = 5, Comment = "Fast service despite full tables.", ReviewDate = new DateTime(2026, 8, 17), IsApproved = true },
                new Review { Id = 18, UserId = 28, CustomerName = "Sherif Hamdy", Rating = 5, Comment = "VIP lounge service was top notch.", ReviewDate = new DateTime(2026, 8, 18), IsApproved = true },
                new Review { Id = 19, UserId = 29, CustomerName = "Heba Mahmoud", Rating = 4, Comment = "Great coffee selection for breakfast.", ReviewDate = new DateTime(2026, 8, 19), IsApproved = true },
                new Review { Id = 20, UserId = 30, CustomerName = "Mahmoud Hassan", Rating = 5, Comment = "Salmon fillet was tender and delicious.", ReviewDate = new DateTime(2026, 8, 20), IsApproved = true },
                new Review { Id = 21, UserId = null, CustomerName = "George Habib", Rating = 5, Comment = "Wonderful experience for dinner date.", ReviewDate = new DateTime(2026, 8, 21), IsApproved = true },
                new Review { Id = 22, UserId = null, CustomerName = "Mariam Badr", Rating = 4, Comment = "Nice ambience and polite waiters.", ReviewDate = new DateTime(2026, 8, 22), IsApproved = true },
                new Review { Id = 23, UserId = null, CustomerName = "Sherif Nader", Rating = 5, Comment = "Truffle fries are addicting!", ReviewDate = new DateTime(2026, 8, 23), IsApproved = true },
                new Review { Id = 24, UserId = null, CustomerName = "Dina Fathi", Rating = 3, Comment = "A bit expensive but food quality is good.", ReviewDate = new DateTime(2026, 8, 24), IsApproved = true },
                new Review { Id = 25, UserId = null, CustomerName = "Adham Galal", Rating = 5, Comment = "Burger patty was juicy and fresh.", ReviewDate = new DateTime(2026, 8, 25), IsApproved = true },
                new Review { Id = 26, UserId = null, CustomerName = "Mona Saber", Rating = 5, Comment = "Best risotto I have tasted in Cairo.", ReviewDate = new DateTime(2026, 8, 26), IsApproved = true },
                new Review { Id = 27, UserId = null, CustomerName = "Hazem Alaa", Rating = 4, Comment = "Will definitely visit again next week.", ReviewDate = new DateTime(2026, 8, 27), IsApproved = true },
                new Review { Id = 28, UserId = null, CustomerName = "Sahar Essam", Rating = 5, Comment = "High quality food presentation.", ReviewDate = new DateTime(2026, 8, 28), IsApproved = true },
                new Review { Id = 29, UserId = null, CustomerName = "Karim Raafat", Rating = 1, Comment = "Rude waiter at door.", ReviewDate = new DateTime(2026, 8, 29), IsApproved = false },
                new Review { Id = 30, UserId = null, CustomerName = "Engy Shawky", Rating = 5, Comment = "Pistachio gelato is incredible!", ReviewDate = new DateTime(2026, 8, 30), IsApproved = true }
            );
        }
    }
}