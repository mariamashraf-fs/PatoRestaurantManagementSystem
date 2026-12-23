using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PatoRestuarant.Models;

namespace PatoRestuarant.Data.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(c => c.Id);

            builder.HasData(
                new Category { Id = 1, Name = "Soups & Broths", Description = "Warm handcrafted soups made daily", DisplayOrder = 1 },
                new Category { Id = 2, Name = "Cold Appetizers", Description = "Fresh salads and bruschetta", DisplayOrder = 2 },
                new Category { Id = 3, Name = "Hot Appetizers", Description = "Fried mozzarella, calamari and garlic bread", DisplayOrder = 2 },
                new Category { Id = 4, Name = "Salads", Description = "Organic green salads with special dressings", DisplayOrder = 4 },
                new Category { Id = 5, Name = "Handcrafted Pasta", Description = "Authentic Italian pasta made fresh", DisplayOrder = 5 },
                new Category { Id = 6, Name = "Wood-fired Pizza", Description = "Traditional Neapolitan pizzas", DisplayOrder = 6 },
                new Category { Id = 7, Name = "Risotto", Description = "Creamy Arborio rice with gourmet ingredients", DisplayOrder = 7 },
                new Category { Id = 8, Name = "Prime Steaks", Description = "Aged beef steaks cooked to perfection", DisplayOrder = 3 },
                new Category { Id = 9, Name = "Chicken Delights", Description = "Grilled and roasted chicken dishes", DisplayOrder = 9 },
                new Category { Id = 10, Name = "Fresh Seafood", Description = "Ocean fresh salmon, shrimp, and fish", DisplayOrder = 4 },
                new Category { Id = 11, Name = "Gourmet Burgers", Description = "Juicy beef and chicken burgers", DisplayOrder = 11 },
                new Category { Id = 12, Name = "Paninis & Sandwiches", Description = "Toasted Italian bread sandwiches", DisplayOrder = 12 },
                new Category { Id = 13, Name = "Kids Menu", Description = "Healthy and fun meals for children", DisplayOrder = 13 },
                new Category { Id = 14, Name = "Side Dishes", Description = "Mashed potatoes, fries, and grilled veggies", DisplayOrder = 14 },
                new Category { Id = 15, Name = "Italian Desserts", Description = "Tiramisu, panna cotta, and cannoli", DisplayOrder = 6 },
                new Category { Id = 16, Name = "Cakes & Pastries", Description = "Warm molten cake and cheesecakes", DisplayOrder = 5 },
                new Category { Id = 17, Name = "Artisan Ice Cream", Description = "Handcrafted gelatos in various flavors", DisplayOrder = 17 },
                new Category { Id = 18, Name = "Espresso Bar", Description = "Hot coffees brewed from Arabica beans", DisplayOrder = 18 },
                new Category { Id = 19, Name = "Specialty Hot Drinks", Description = "Hot chocolate, matcha, and herbal teas", DisplayOrder = 19 },
                new Category { Id = 20, Name = "Iced Coffees", Description = "Chilled espressos and frappes", DisplayOrder = 20 },
                new Category { Id = 21, Name = "Fresh Juices", Description = "100% natural fruit squeezed juices", DisplayOrder = 21 },
                new Category { Id = 22, Name = "Signature Mocktails", Description = "Refreshing non-alcoholic cocktails", DisplayOrder = 22 },
                new Category { Id = 23, Name = "Smoothies", Description = "Thick blend of fresh fruits and yogurt", DisplayOrder = 1 },
                new Category { Id = 24, Name = "Soft Drinks & Water", Description = "Sparkling water and sodas", DisplayOrder = 24 },
                new Category { Id = 25, Name = "Breakfast Specials", Description = "Omelettes, pancakes and croissants", DisplayOrder = 25 },
                new Category { Id = 26, Name = "Chef Specials", Description = "Exclusive seasonal dishes by Head Chef", DisplayOrder = 26 },
                new Category { Id = 27, Name = "Vegan Options", Description = "100% plant-based delicious meals", DisplayOrder = 27 },
                new Category { Id = 28, Name = "Keto Delights", Description = "Low carb high protein gourmet meals", DisplayOrder = 28 },
                new Category { Id = 29, Name = "Family Platter", Description = "Large meals designed for sharing", DisplayOrder = 29 },
                new Category { Id = 30, Name = "Sauces & Extra Dips", Description = "Extra truffle mayo, BBQ and cheese sauce", DisplayOrder = 30 }
            );
        }
    }
}