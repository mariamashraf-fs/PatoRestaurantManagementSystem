using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Data.Configurations
{
    public class MessageConfiguration : IEntityTypeConfiguration<Message>
    {
        public void Configure(EntityTypeBuilder<Message> builder)
        {
            builder.HasKey(m => m.Id);

            builder.HasOne(m => m.User)
                   .WithMany(u => u.Messages)
                   .HasForeignKey(m => m.UserId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasData(
                new Message { Id = 1, SenderName = "Dalia Mostafa", SenderEmail = "dalia@example.com", Subject = "Private Event Inquiry", MessageBody = "Can I book the VIP lounge for a birthday party of 15 people?", SentAt = new DateTime(2026, 8, 1, 10, 30, 0), IsRead = true },
                new Message { Id = 2, SenderName = "Ahmed Zaki", SenderEmail = "ahmed.z@example.com", Subject = "Catering Services", MessageBody = "Do you provide outdoor catering for corporate events?", SentAt = new DateTime(2026, 8, 2, 11, 15, 0), IsRead = true },
                new Message { Id = 3, SenderName = "Yasmine Said", SenderEmail = "yasmine@example.com", Subject = "Feedback about dinner", MessageBody = "We had an amazing time yesterday, special thanks to Waiter Mona!", SentAt = new DateTime(2026, 8, 3, 09, 0, 0), IsRead = true },
                new Message { Id = 4, SenderName = "Eman Sabry", SenderEmail = "eman.s@example.com", Subject = "Gluten Free Options", MessageBody = "Hello, do you have gluten free pasta or pizza available on menu?", SentAt = new DateTime(2026, 8, 4, 14, 20, 0), IsRead = true },
                new Message { Id = 5, SenderName = "Kareem Farouk", SenderEmail = "karim.f@example.com", Subject = "Reservation Change", MessageBody = "I would like to change my guest count from 4 to 6 for tomorrow.", SentAt = new DateTime(2026, 8, 5, 16, 45, 0), IsRead = false },
                new Message { Id = 6, SenderName = "Noura Alaa", SenderEmail = "noura.a@example.com", Subject = "Job Application Inquiry", MessageBody = "Are you currently hiring experienced waitstaff or receptionists?", SentAt = new DateTime(2026, 8, 6, 12, 10, 0), IsRead = false },
                new Message { Id = 7, SenderName = "Hassan Sherif", SenderEmail = "hassan.s@example.com", Subject = "Valet Parking Request", MessageBody = "Is valet parking service available directly in front of restaurant?", SentAt = new DateTime(2026, 8, 7, 18, 0, 0), IsRead = true },
                new Message { Id = 8, SenderName = "Mona Tarek", SenderEmail = "mona.t@example.com", Subject = "Lost Item Inquiry", MessageBody = "I left a black handbag at Table 5 last night. Was it found?", SentAt = new DateTime(2026, 8, 8, 10, 0, 0), IsRead = true },
                new Message { Id = 9, SenderName = "Ziad Khaled", SenderEmail = "ziad.k@example.com", Subject = "Large Group Booking", MessageBody = "We need a table for 25 people for graduation dinner.", SentAt = new DateTime(2026, 8, 9, 15, 30, 0), IsRead = false },
                new Message { Id = 10, SenderName = "Rania Fouad", SenderEmail = "rania.f@example.com", Subject = "Wedding Anniversary Decor", MessageBody = "Can you arrange flowers on table for our anniversary dinner?", SentAt = new DateTime(2026, 8, 10, 11, 0, 0), IsRead = false },
                new Message { Id = 11, SenderName = "Sameh Hassan", SenderEmail = "sameh.h@example.com", Subject = "Menu Price Question", MessageBody = "What is the price per person for the seafood platter?", SentAt = new DateTime(2026, 8, 11, 13, 15, 0), IsRead = true },
                new Message { Id = 12, SenderName = "Dina Ragab", SenderEmail = "dina.r@example.com", Subject = "Vegan Food Options", MessageBody = "Are all salad dressings vegan friendly?", SentAt = new DateTime(2026, 8, 12, 17, 40, 0), IsRead = true },
                new Message { Id = 13, SenderName = "Omar Badr", SenderEmail = "omar.b@example.com", Subject = "Live Saxophone Schedule", MessageBody = "What days of week do you have live music performances?", SentAt = new DateTime(2026, 8, 13, 19, 0, 0), IsRead = false },
                new Message { Id = 14, SenderName = "Passant Nabil", SenderEmail = "passant.n@example.com", Subject = "Gift Voucher Purchase", MessageBody = "Can I purchase a dining gift voucher online for a friend?", SentAt = new DateTime(2026, 8, 14, 09, 30, 0), IsRead = false },
                new Message { Id = 15, SenderName = "Tarek Hosny", SenderEmail = "tarek.h@example.com", Subject = "Business Lunch Menu", MessageBody = "Do you have a fixed price fast service business lunch menu?", SentAt = new DateTime(2026, 8, 15, 12, 0, 0), IsRead = true },
                new Message { Id = 16, SenderName = "Laila Said", SenderEmail = "laila.s@example.com", Subject = "Wheelchair Accessibility", MessageBody = "Is the outdoor garden area wheelchair accessible?", SentAt = new DateTime(2026, 8, 16, 14, 50, 0), IsRead = true },
                new Message { Id = 17, SenderName = "Mostafa Gamal", SenderEmail = "mostafa.g@example.com", Subject = "Outdoor Seating Heater", MessageBody = "Are garden tables equipped with heaters during evening?", SentAt = new DateTime(2026, 8, 17, 16, 10, 0), IsRead = false },
                new Message { Id = 18, SenderName = "Soha Farouk", SenderEmail = "soha.f@example.com", Subject = "Cake Bring In Policy", MessageBody = "Is there a fee if we bring our own birthday cake?", SentAt = new DateTime(2026, 8, 18, 11, 25, 0), IsRead = false },
                new Message { Id = 19, SenderName = "Hazem Hamdy", SenderEmail = "hazem.h@example.com", Subject = "Supplier Partnership", MessageBody = "We distribute premium imported Italian cheeses and cured meats.", SentAt = new DateTime(2026, 8, 19, 10, 0, 0), IsRead = true },
                new Message { Id = 20, SenderName = "Nevin Samy", SenderEmail = "nevin.s@example.com", Subject = "Compliment to Chef", MessageBody = "The Ribeye steak was cooked to absolute perfection tonight!", SentAt = new DateTime(2026, 8, 20, 22, 15, 0), IsRead = true },
                new Message { Id = 21, UserId = null, SenderName = "Ehab Adel", SenderEmail = "ehab.a@example.com", Subject = "Opening Hours Friday", MessageBody = "What time do you open for Friday brunch?", SentAt = new DateTime(2026, 8, 21, 08, 0, 0), IsRead = true },
                new Message { Id = 22, UserId = null, SenderName = "Mariam Refaat", SenderEmail = "mariam.r@example.com", Subject = "Kids Play Area", MessageBody = "Is there an indoor kids play area or entertainment?", SentAt = new DateTime(2026, 8, 22, 13, 0, 0), IsRead = false },
                new Message { Id = 23, UserId = null, SenderName = "Wael Saber", SenderEmail = "wael.s@example.com", Subject = "Private Cooking Class", MessageBody = "Do you organize private pasta cooking classes for couples?", SentAt = new DateTime(2026, 8, 23, 15, 20, 0), IsRead = false },
                new Message { Id = 24, UserId = null, SenderName = "Ghada Youssef", SenderEmail = "ghada.y@example.com", Subject = "Food Allergy Warning", MessageBody = "I am severely allergic to peanut oil. Is it used in kitchen?", SentAt = new DateTime(2026, 8, 24, 17, 0, 0), IsRead = true },
                new Message { Id = 25, UserId = null, SenderName = "Amr Magdy", SenderEmail = "amr.m@example.com", Subject = "Corporate Discount", MessageBody = "Does Pato offer discounts for company employee ID holders?", SentAt = new DateTime(2026, 8, 25, 11, 45, 0), IsRead = false },
                new Message { Id = 26, UserId = null, SenderName = "Reem Hassan", SenderEmail = "reem.h@example.com", Subject = "Table Reservation Delay", MessageBody = "Can we hold our table reservation for 30 minutes if late?", SentAt = new DateTime(2026, 8, 26, 19, 10, 0), IsRead = false },
                new Message { Id = 27, UserId = null, SenderName = "Khaled Fathy", SenderEmail = "khaled.f@example.com", Subject = "Shisha Service Question", MessageBody = "Do you serve shisha in the outdoor garden area?", SentAt = new DateTime(2026, 8, 27, 20, 0, 0), IsRead = true },
                new Message { Id = 28, UserId = null, SenderName = "Salma Kamel", SenderEmail = "salma.k@example.com", Subject = "Photography Permit", MessageBody = "Can we bring a professional photographer for a dinner shoot?", SentAt = new DateTime(2026, 8, 28, 14, 30, 0), IsRead = false },
                new Message { Id = 29, UserId = null, SenderName = "Mahmoud Reda", SenderEmail = "mahmoud.r@example.com", Subject = "Payment Methods", MessageBody = "Do you accept American Express credit cards?", SentAt = new DateTime(2026, 8, 29, 16, 0, 0), IsRead = true },
                new Message { Id = 30, UserId = null, SenderName = "Engy Sameh", SenderEmail = "engy.s@example.com", Subject = "New Year Event Tickets", MessageBody = "When will tickets for New Year Eve dinner be available?", SentAt = new DateTime(2026, 8, 30, 18, 45, 0), IsRead = false }
            );
        }
    }
}