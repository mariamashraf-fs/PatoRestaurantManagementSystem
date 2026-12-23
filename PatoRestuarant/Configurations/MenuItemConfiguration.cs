using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Data.Configurations
{
    public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(EntityTypeBuilder<MenuItem> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Price).HasPrecision(18, 2);
            builder.HasOne(m => m.Category)
                   .WithMany(c => c.MenuItems)
                   .HasForeignKey(m => m.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasData(
                new MenuItem { Id = 1, CategoryId = 1, Name = "Creamy Wild Mushroom Soup", Description = "Rich mushroom broth with fresh herbs", Price = 110, ImageUrl = "/images/menu/soup.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 2, CategoryId = 2, Name = "Bruschetta Pomodoro", Description = "Toasted sourdough with basil and tomatoes", Price = 95, ImageUrl = "/images/menu/bruschetta.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 3, CategoryId = 3, Name = "Fried Calamari Rings", Description = "Crispy squid served with marinara dip", Price = 180, ImageUrl = "/images/menu/calamari.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 4, CategoryId = 4, Name = "Chicken Caesar Salad", Description = "Romaine lettuce, parmesan, grilled chicken", Price = 160, ImageUrl = "/images/menu/caesar.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 5, CategoryId = 5, Name = "Fettuccine Alfredo", Description = "Fresh pasta in rich parmesan cream sauce", Price = 230, ImageUrl = "/images/menu/fettuccine.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 6, CategoryId = 5, Name = "Spaghetti Bolognese", Description = "Classic minced beef tomato sauce pasta", Price = 210, ImageUrl = "/images/menu/spaghetti.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 7, CategoryId = 6, Name = "Pizza Margherita", Description = "San Marzano tomatoes, mozzarella, basil", Price = 190, ImageUrl = "/images/menu/margherita.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 8, CategoryId = 6, Name = "Pizza Pepperoni", Description = "Spicy beef pepperoni with extra mozzarella", Price = 240, ImageUrl = "/images/menu/pepperoni.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 9, CategoryId = 7, Name = "Truffle Mushroom Risotto", Description = "Arborio rice with black truffle paste", Price = 290, ImageUrl = "/images/menu/risotto.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 10, CategoryId = 8, Name = "Grilled Prime Ribeye 300g", Description = "Aged beef served with rosemary butter", Price = 480, ImageUrl = "/images/menu/steak.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 11, CategoryId = 8, Name = "Beef Tenderloin Fillet", Description = "Tender beef with pepper mushroom sauce", Price = 520, ImageUrl = "/images/menu/tenderloin.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 12, CategoryId = 9, Name = "Grilled Herb Chicken", Description = "Marinated chicken breast with roasted veggies", Price = 260, ImageUrl = "/images/menu/chicken.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 13, CategoryId = 10, Name = "Atlantic Salmon Fillet", Description = "Pan-seared salmon with lemon cream sauce", Price = 420, ImageUrl = "/images/menu/salmon.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 14, CategoryId = 10, Name = "Jumbo Grilled Shrimp", Description = "Marinated shrimp with garlic butter", Price = 460, ImageUrl = "/images/menu/shrimp.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 15, CategoryId = 11, Name = "Pato Truffle Burger", Description = "Angus beef patty with truffle mayo and cheddar", Price = 220, ImageUrl = "/images/menu/burger.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 16, CategoryId = 12, Name = "Chicken Panini", Description = "Grilled chicken, pesto sauce, and mozzarella", Price = 150, ImageUrl = "/images/menu/panini.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 17, CategoryId = 13, Name = "Kids Mini Burger & Fries", Description = "Juicy mini beef burger served with fries", Price = 110, ImageUrl = "/images/menu/kids-burger.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 18, CategoryId = 14, Name = "Truffle Parmesan Fries", Description = "Crispy French fries with truffle oil", Price = 85, ImageUrl = "/images/menu/fries.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 19, CategoryId = 15, Name = "Classic Tiramisu", Description = "Espresso soaked ladyfingers with mascarpone", Price = 130, ImageUrl = "/images/menu/tiramisu.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 20, CategoryId = 16, Name = "Chocolate Lava Cake", Description = "Warm chocolate cake with vanilla ice cream", Price = 145, ImageUrl = "/images/menu/lava-cake.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 21, CategoryId = 17, Name = "Pistachio Gelato Cup", Description = "Artisan Italian pistachio ice cream", Price = 90, ImageUrl = "/images/menu/gelato.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 22, CategoryId = 18, Name = "Double Espresso", Description = "Rich dark roast Italian espresso", Price = 50, ImageUrl = "/images/menu/espresso.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 23, CategoryId = 18, Name = "Cappuccino", Description = "Espresso topped with foamed milk", Price = 65, ImageUrl = "/images/menu/cappuccino.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 24, CategoryId = 19, Name = "Spanish Hot Latte", Description = "Espresso mixed with condensed milk", Price = 75, ImageUrl = "/images/menu/latte.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 25, CategoryId = 20, Name = "Iced Caramel Macchiato", Description = "Cold coffee with milk and caramel drizzle", Price = 80, ImageUrl = "/images/menu/iced-caramel.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 26, CategoryId = 21, Name = "Fresh Orange Juice", Description = "Squeezed 100% natural orange juice", Price = 60, ImageUrl = "/images/menu/orange.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 27, CategoryId = 22, Name = "Passion Fruit Mojito", Description = "Mint, lime, passion fruit pulp, soda", Price = 85, ImageUrl = "/images/menu/mojito.jpg", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 28, CategoryId = 23, Name = "Strawberry Banana Smoothie", Description = "Blended fresh strawberries, banana, yogurt", Price = 75, ImageUrl = "/images/menu/smoothie.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 29, CategoryId = 25, Name = "Pato Eggs Benedict", Description = "Poached eggs, smoked turkey, hollandaise", Price = 170, ImageUrl = "/images/menu/eggs.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 30, CategoryId = 26, Name = "Chef Special Lamb Cutlets", Description = "Pan roasted lamb chops with mint gravy", Price = 560, ImageUrl = "/images/menu/lamb.jpg", IsAvailable = true, IsSpecial = true },

                new MenuItem { Id = 31, CategoryId = 3, Name = "Mozzarella Sticks", Description = "Crispy breaded mozzarella served with tomato dip", Price = 125, ImageUrl = "/images/events/120811c4-a02a-4b69-81e5-ae24240d01cd.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 32, CategoryId = 3, Name = "Garlic Bread", Description = "Toasted Italian bread with garlic butter and herbs", Price = 75, ImageUrl = "/images/menu/bruschetta.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 33, CategoryId = 3, Name = "Chicken Wings", Description = "Crispy chicken wings tossed in signature sauce", Price = 155, ImageUrl = "/images/events/9ee7319f-fd24-46c5-be8b-283104e5cc83.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 34, CategoryId = 3, Name = "Crispy Chicken Strips", Description = "Golden fried chicken strips served with creamy dipping sauce", Price = 145, ImageUrl = "/images/events/event-8.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 35, CategoryId = 3, Name = "Dynamite Shrimp", Description = "Crispy shrimp tossed in a spicy creamy signature sauce", Price = 240, ImageUrl = "/images/menu/shrimp.jpg", IsAvailable = true, IsSpecial = true },

                // Cakes & Pastries - CategoryId 16
                new MenuItem { Id = 36, CategoryId = 16, Name = "New York Cheesecake", Description = "Classic creamy cheesecake with a buttery biscuit crust", Price = 150, ImageUrl = "/images/our-menu-16.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 37, CategoryId = 16, Name = "Apple Tart", Description = "Warm baked apple tart with cinnamon and caramel sauce", Price = 135, ImageUrl = "/images/photo-gallery-thumb-04.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 38, CategoryId = 16, Name = "Chocolate Brownie", Description = "Rich fudgy chocolate brownie served warm", Price = 120, ImageUrl = "/images/blog-07.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 39, CategoryId = 16, Name = "Butter Croissant", Description = "Freshly baked French-style buttery croissant", Price = 85, ImageUrl = "/images/our-story-01.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 40, CategoryId = 16, Name = "Pistachio Cake", Description = "Soft pistachio cake with creamy vanilla frosting", Price = 145, ImageUrl = "/images/photo-gallery-thumb-05.webp", IsAvailable = true, IsSpecial = true },

                // Fresh Seafood - CategoryId 10
                new MenuItem { Id = 41, CategoryId = 10, Name = "Grilled Sea Bass", Description = "Fresh sea bass fillet grilled with lemon, herbs and vegetables", Price = 390, ImageUrl = "/images/events/event-25.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 42, CategoryId = 10, Name = "Crispy Fish & Chips", Description = "Golden fried fish served with crispy fries and tartar sauce", Price = 280, ImageUrl = "/images/menu/fries.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 43, CategoryId = 10, Name = "Seafood Linguine", Description = "Fresh linguine with shrimp, calamari and seafood tomato sauce", Price = 320, ImageUrl = "/images/our-menu-10.webp", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 44, CategoryId = 10, Name = "Garlic Butter Calamari", Description = "Tender calamari sautéed with garlic butter, lemon and herbs", Price = 310, ImageUrl = "/images/menu/calamari.jpg", IsAvailable = true, IsSpecial = false },

                // Smoothies - CategoryId 23
                new MenuItem { Id = 45, CategoryId = 23, Name = "Mango Smoothie", Description = "Creamy blended mango with fresh yogurt", Price = 85, ImageUrl = "/images/photo-gallery-thumb-10.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 46, CategoryId = 23, Name = "Mixed Berry Smoothie", Description = "Fresh berries blended with yogurt for a rich fruity flavor", Price = 90, ImageUrl = "/images/photo-gallery-thumb-11.webp", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 47, CategoryId = 23, Name = "Chocolate Banana Smoothie", Description = "Creamy banana smoothie blended with rich chocolate", Price = 90, ImageUrl = "/images/blog-06.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 48, CategoryId = 23, Name = "Pineapple Coconut Smoothie", Description = "Refreshing pineapple blended with creamy coconut", Price = 85, ImageUrl = "/images/our-story-01.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 49, CategoryId = 23, Name = "Peach Smoothie", Description = "Fresh peaches blended with creamy yogurt", Price = 85, ImageUrl = "/images/our-menu-16.webp", IsAvailable = true, IsSpecial = false },

                // Prime Steaks - CategoryId 8
                new MenuItem { Id = 50, CategoryId = 8, Name = "Grilled Beef Striploin", Description = "Premium striploin steak grilled and served with rosemary butter", Price = 450, ImageUrl = "/images/events/event-17.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 51, CategoryId = 8, Name = "Peppercorn Steak", Description = "Tender grilled beef steak with creamy black pepper sauce", Price = 490, ImageUrl = "/images/our-menu-10.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 52, CategoryId = 8, Name = "Beef Carpaccio", Description = "Thinly sliced premium beef with parmesan and fresh herbs", Price = 420, ImageUrl = "/images/blog-07.webp", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 53, CategoryId = 8, Name = "Grilled Beef Medallions", Description = "Tender beef medallions served with roasted vegetables and sauce", Price = 510, ImageUrl = "/images/photo-gallery-thumb-05.webp", IsAvailable = true, IsSpecial = true },

                // Italian Desserts - CategoryId 15
                new MenuItem { Id = 54, CategoryId = 15, Name = "Panna Cotta", Description = "Silky Italian cream dessert served with berry sauce", Price = 125, ImageUrl = "/images/our-menu-16.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 55, CategoryId = 15, Name = "Cannoli Siciliani", Description = "Crispy pastry shells filled with sweet ricotta cream", Price = 130, ImageUrl = "/images/photo-gallery-thumb-04.webp", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 56, CategoryId = 15, Name = "Affogato", Description = "Vanilla gelato topped with a shot of hot Italian espresso", Price = 110, ImageUrl = "/images/menu/espresso.jpg", IsAvailable = true, IsSpecial = false },
                new MenuItem { Id = 57, CategoryId = 15, Name = "Italian Chocolate Mousse", Description = "Rich and smooth chocolate mousse with dark chocolate", Price = 125, ImageUrl = "/images/blog-06.webp", IsAvailable = true, IsSpecial = true },
                new MenuItem { Id = 58, CategoryId = 15, Name = "Pistachio Mascarpone Cream", Description = "Creamy mascarpone dessert with pistachio and vanilla", Price = 135, ImageUrl = "/images/photo-gallery-thumb-10.webp", IsAvailable = true, IsSpecial = false }
                );
        }
    }
}