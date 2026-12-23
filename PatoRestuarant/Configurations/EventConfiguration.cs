using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Data.Configurations
{
    public class EventConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.HasKey(e => e.Id);

            builder.Property(e => e.PricePerPerson).HasPrecision(18, 2); 

            builder.HasData(
                new Event { Id = 1, Title = "Live Saxophone Night", Description = "Romantic live saxophone acoustic performance", EventDate = new DateTime(2026, 9, 10, 20, 0, 0), ImageUrl = "/images/events/event-1.jpg", PricePerPerson = 150, MaxAttendees = 50, IsActive = true },
                new Event { Id = 2, Title = "Fresh Pasta Making Class", Description = "Hands on masterclass with Head Chef Kareem", EventDate = new DateTime(2026, 9, 15, 16, 0, 0), ImageUrl = "/images/events/event-2.jpg", PricePerPerson = 300, MaxAttendees = 15, IsActive = true },
                new Event { Id = 3, Title = "Italian Wine & Steak Tasting", Description = "5 course steak dinner paired with mocktails", EventDate = new DateTime(2026, 9, 20, 19, 30, 0), ImageUrl = "/images/events/event-3.jpg", PricePerPerson = 450, MaxAttendees = 30, IsActive = true },
                new Event { Id = 4, Title = "Classical Piano Night", Description = "Soft piano classical melodies during dinner", EventDate = new DateTime(2026, 9, 25, 20, 0, 0), ImageUrl = "/images/events/event-4.jpg", PricePerPerson = 120, MaxAttendees = 60, IsActive = true },
                new Event { Id = 5, Title = "Neapolitan Pizza Workshop for Kids", Description = "Fun baking pizza class for children", EventDate = new DateTime(2026, 10, 1, 11, 0, 0), ImageUrl = "/images/events/event-5.jpg", PricePerPerson = 200, MaxAttendees = 20, IsActive = true },
                new Event { Id = 6, Title = "Acoustic Guitar Evening", Description = "Relaxing Spanish guitar performance in Garden", EventDate = new DateTime(2026, 10, 5, 20, 0, 0), ImageUrl = "/images/events/event-6.jpg", PricePerPerson = 100, MaxAttendees = 40, IsActive = true },
                new Event { Id = 7, Title = "Seafood Extravaganza Night", Description = "Buffet featuring fresh Atlantic ocean seafood", EventDate = new DateTime(2026, 10, 10, 19, 0, 0), ImageUrl = "/images/events/event-7.jpg", PricePerPerson = 500, MaxAttendees = 50, IsActive = true },
                new Event { Id = 8, Title = "Tiramisu & Dessert Masterclass", Description = "Learn secrets of authentic Italian sweets", EventDate = new DateTime(2026, 10, 15, 15, 0, 0), ImageUrl = "/images/events/event-8.jpg", PricePerPerson = 250, MaxAttendees = 15, IsActive = true },
                new Event { Id = 9, Title = "Barista Coffee Tasting Session", Description = "Explore different Arabica coffee bean origins", EventDate = new DateTime(2026, 10, 20, 10, 30, 0), ImageUrl = "/images/events/event-9.jpg", PricePerPerson = 150, MaxAttendees = 25, IsActive = true },
                new Event { Id = 10, Title = "Halloween Family Dinner Special", Description = "Themed decorations, special menu and treats", EventDate = new DateTime(2026, 10, 31, 18, 0, 0), ImageUrl = "/images/events/event-10.jpg", PricePerPerson = 220, MaxAttendees = 80, IsActive = true },
                new Event { Id = 11, Title = "Truffle & Mushroom Culinary Night", Description = "Exclusive menu starring imported Italian truffles", EventDate = new DateTime(2026, 11, 5, 20, 0, 0), ImageUrl = "/images/events/event-11.jpg", PricePerPerson = 600, MaxAttendees = 25, IsActive = true },
                new Event { Id = 12, Title = "Jazz Quartet Live Concert", Description = "Full 4 piece jazz band live performance", EventDate = new DateTime(2026, 11, 10, 20, 30, 0), ImageUrl = "/images/events/event-12.jpg", PricePerPerson = 180, MaxAttendees = 70, IsActive = true },
                new Event { Id = 13, Title = "Artisan Bread Baking Workshop", Description = "Learn sourdough and focaccia bread baking", EventDate = new DateTime(2026, 11, 15, 12, 0, 0), ImageUrl = "/images/events/event-13.jpg", PricePerPerson = 280, MaxAttendees = 12, IsActive = true },
                new Event { Id = 14, Title = "Barbecue & Grill Garden Festival", Description = "Outdoor live grilling station with prime meats", EventDate = new DateTime(2026, 11, 20, 17, 0, 0), ImageUrl = "/images/events/event-14.jpg", PricePerPerson = 380, MaxAttendees = 90, IsActive = true },
                new Event { Id = 15, Title = "Thanksgiving Dinner Buffet", Description = "Traditional roasted turkey with stuffing", EventDate = new DateTime(2026, 11, 26, 18, 30, 0), ImageUrl = "/images/events/event-15.jpg", PricePerPerson = 420, MaxAttendees = 80, IsActive = true },
                new Event { Id = 16, Title = "Violin Solo Dinner Night", Description = "Elegant classical violin background performance", EventDate = new DateTime(2026, 12, 1, 20, 0, 0), ImageUrl = "/images/events/event-16.jpg", PricePerPerson = 140, MaxAttendees = 50, IsActive = true },
                new Event { Id = 17, Title = "Winter Hot Beverage Launch", Description = "Free tasting of new winter coffee and drinks", EventDate = new DateTime(2026, 12, 5, 16, 0, 0), ImageUrl = "/images/events/event-17.jpg", PricePerPerson = 80, MaxAttendees = 40, IsActive = true },
                new Event { Id = 18, Title = "Italian Christmas Feast", Description = "Traditional festive Italian dishes and carolers", EventDate = new DateTime(2026, 12, 24, 19, 0, 0), ImageUrl = "/images/events/event-18.jpg", PricePerPerson = 480, MaxAttendees = 100, IsActive = true },
                new Event { Id = 19, Title = "New Years Eve Gala Dinner", Description = "Countdown celebration with live band and champagne", EventDate = new DateTime(2026, 12, 31, 21, 0, 0), ImageUrl = "/images/events/event-19.jpg", PricePerPerson = 750, MaxAttendees = 120, IsActive = true },
                new Event { Id = 20, Title = "New Year Brunch Party", Description = "Relaxing morning brunch to start the new year", EventDate = new DateTime(2027, 1, 1, 11, 30, 0), ImageUrl = "/images/events/event-20.jpg", PricePerPerson = 250, MaxAttendees = 60, IsActive = true },
                new Event { Id = 21, Title = "Flute & Harp Duet Evening", Description = "Peaceful instrumental music in window area", EventDate = new DateTime(2027, 1, 10, 20, 0, 0), ImageUrl = "/images/events/event-21.jpg", PricePerPerson = 130, MaxAttendees = 45, IsActive = true },
                new Event { Id = 22, Title = "Mocktail Mixology Masterclass", Description = "Learn to create signature drinks like a bartender", EventDate = new DateTime(2027, 1, 15, 17, 0, 0), ImageUrl = "/images/events/event-22.jpg", PricePerPerson = 220, MaxAttendees = 18, IsActive = true },
                new Event { Id = 23, Title = "Prime Rib Roast Special Night", Description = "Slow roasted ribeye sliced live at table", EventDate = new DateTime(2027, 1, 20, 19, 30, 0), ImageUrl = "/images/events/event-23.jpg", PricePerPerson = 520, MaxAttendees = 35, IsActive = true },
                new Event { Id = 24, Title = "Romantic Valentines Eve", Description = "Candlelight dinner setup with rose petals", EventDate = new DateTime(2027, 2, 14, 19, 0, 0), ImageUrl = "/images/events/event-24.jpg", PricePerPerson = 550, MaxAttendees = 60, IsActive = true },
                new Event { Id = 25, Title = "Risotto Cooking Secrets Class", Description = "Mastering Arborio rice texture with Head Chef", EventDate = new DateTime(2027, 2, 20, 15, 30, 0), ImageUrl = "/images/events/event-25.jpg", PricePerPerson = 320, MaxAttendees = 15, IsActive = true },
                new Event { Id = 26, Title = "Spring Floral Garden Party", Description = "Fresh outdoor spring brunch surrounded by flowers", EventDate = new DateTime(2027, 3, 5, 12, 0, 0), ImageUrl = "/images/events/event-26.jpg", PricePerPerson = 270, MaxAttendees = 70, IsActive = true },
                new Event { Id = 27, Title = "Mothers Day Celebration Dinner", Description = "Special gift for mothers and multi course menu", EventDate = new DateTime(2027, 3, 21, 18, 0, 0), ImageUrl = "/images/events/event-27.jpg", PricePerPerson = 360, MaxAttendees = 90, IsActive = true },
                new Event { Id = 28, Title = "Handcrafted Gelato Festival", Description = "Unlimited tasting of 15 handcrafted gelato flavors", EventDate = new DateTime(2027, 4, 1, 14, 0, 0), ImageUrl = "/images/events/event-28.jpg", PricePerPerson = 160, MaxAttendees = 100, IsActive = true },
                new Event { Id = 29, Title = "Cellist Live Performance", Description = "Deep cello acoustics in main hall dining area", EventDate = new DateTime(2027, 4, 15, 20, 0, 0), ImageUrl = "/images/events/event-29.jpg", PricePerPerson = 150, MaxAttendees = 50, IsActive = true },
                new Event { Id = 30, Title = "VIP Gourmet Chef Tasting Experience", Description = "7 course chef surprise menu with paired beverages", EventDate = new DateTime(2027, 5, 1, 20, 0, 0), ImageUrl = "/images/events/event-30.jpg", PricePerPerson = 850, MaxAttendees = 12, IsActive = true }
            );
        }
    }
}