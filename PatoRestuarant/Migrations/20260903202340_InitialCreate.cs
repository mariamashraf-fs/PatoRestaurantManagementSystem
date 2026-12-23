using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PatoRestuarant.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EventDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PricePerPerson = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    MaxAttendees = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TableNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    LocationArea = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MenuItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    IsSpecial = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MenuItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MenuItems_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Blogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PublishedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Blogs_Users_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    HireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Shift = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SenderEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MessageBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Messages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Reservations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    GuestCount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SpecialNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    TableId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reservations_Tables_TableId",
                        column: x => x.TableId,
                        principalTable: "Tables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Reservations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReviewDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "DisplayOrder", "Name" },
                values: new object[,]
                {
                    { 1, "Warm handcrafted soups made daily", 1, "Soups & Broths" },
                    { 2, "Fresh salads and bruschetta", 2, "Cold Appetizers" },
                    { 3, "Fried mozzarella, calamari and garlic bread", 3, "Hot Appetizers" },
                    { 4, "Organic green salads with special dressings", 4, "Salads" },
                    { 5, "Authentic Italian pasta made fresh", 5, "Handcrafted Pasta" },
                    { 6, "Traditional Neapolitan pizzas", 6, "Wood-fired Pizza" },
                    { 7, "Creamy Arborio rice with gourmet ingredients", 7, "Risotto" },
                    { 8, "Aged beef steaks cooked to perfection", 8, "Prime Steaks" },
                    { 9, "Grilled and roasted chicken dishes", 9, "Chicken Delights" },
                    { 10, "Ocean fresh salmon, shrimp, and fish", 10, "Fresh Seafood" },
                    { 11, "Juicy beef and chicken burgers", 11, "Gourmet Burgers" },
                    { 12, "Toasted Italian bread sandwiches", 12, "Paninis & Sandwiches" },
                    { 13, "Healthy and fun meals for children", 13, "Kids Menu" },
                    { 14, "Mashed potatoes, fries, and grilled veggies", 14, "Side Dishes" },
                    { 15, "Tiramisu, panna cotta, and cannoli", 15, "Italian Desserts" },
                    { 16, "Warm molten cake and cheesecakes", 16, "Cakes & Pastries" },
                    { 17, "Handcrafted gelatos in various flavors", 17, "Artisan Ice Cream" },
                    { 18, "Hot coffees brewed from Arabica beans", 18, "Espresso Bar" },
                    { 19, "Hot chocolate, matcha, and herbal teas", 19, "Specialty Hot Drinks" },
                    { 20, "Chilled espressos and frappes", 20, "Iced Coffees" },
                    { 21, "100% natural fruit squeezed juices", 21, "Fresh Juices" },
                    { 22, "Refreshing non-alcoholic cocktails", 22, "Signature Mocktails" },
                    { 23, "Thick blend of fresh fruits and yogurt", 23, "Smoothies" },
                    { 24, "Sparkling water and sodas", 24, "Soft Drinks & Water" },
                    { 25, "Omelettes, pancakes and croissants", 25, "Breakfast Specials" },
                    { 26, "Exclusive seasonal dishes by Head Chef", 26, "Chef Specials" },
                    { 27, "100% plant-based delicious meals", 27, "Vegan Options" },
                    { 28, "Low carb high protein gourmet meals", 28, "Keto Delights" },
                    { 29, "Large meals designed for sharing", 29, "Family Platter" },
                    { 30, "Extra truffle mayo, BBQ and cheese sauce", 30, "Sauces & Extra Dips" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "FullName", "HireDate", "IsActive", "JobTitle", "Salary", "Shift", "UserId" },
                values: new object[,]
                {
                    { 11, "Gamal Taha", new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Grill Chef", 13000m, "Evening", null },
                    { 12, "Soha Rabie", new DateTime(2025, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Hostess", 7000m, "Evening", null },
                    { 13, "Adel Badr", new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Waiter", 6500m, "Night", null },
                    { 14, "Marwa Zaki", new DateTime(2025, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Cashier", 7500m, "Morning", null },
                    { 15, "Fady Samir", new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Kitchen Assistant", 5000m, "Morning", null },
                    { 16, "Noha Lotfy", new DateTime(2025, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Waitress", 6500m, "Evening", null },
                    { 17, "Walid Nasr", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Security", 6000m, "Night", null },
                    { 18, "Bassem Essam", new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Valet Driver", 5500m, "Evening", null },
                    { 19, "Laila Kamel", new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Marketing Specialist", 11000m, "Morning", null },
                    { 20, "Hazem Refaat", new DateTime(2025, 10, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Beverage Manager", 14000m, "Evening", null },
                    { 21, "Tarek Shoukry", new DateTime(2025, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Inventory Officer", 8500m, "Morning", null },
                    { 22, "Ghada Anwer", new DateTime(2025, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Waitress", 6500m, "Morning", null },
                    { 23, "Ibrahim Hilal", new DateTime(2025, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Dishwasher", 4500m, "Evening", null },
                    { 24, "Mayar Reda", new DateTime(2025, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "HR Specialist", 10500m, "Morning", null },
                    { 25, "Rami Hosny", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Line Cook", 8000m, "Evening", null },
                    { 26, "Somaya Fathy", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Cleaner", 4500m, "Morning", null },
                    { 27, "Ziad Hamed", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Delivery Driver", 5500m, "Evening", null },
                    { 28, "Eman Sabry", new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Assistant Manager", 16000m, "Morning", null },
                    { 29, "Othman Mansour", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Baker", 9000m, "Night", null },
                    { 30, "Karim Farouk", new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Sommelier", 12000m, "Evening", null }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Description", "EventDate", "ImageUrl", "IsActive", "MaxAttendees", "PricePerPerson", "Title" },
                values: new object[,]
                {
                    { 1, "Romantic live saxophone acoustic performance", new DateTime(2026, 9, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-1.jpg", true, 50, 150m, "Live Saxophone Night" },
                    { 2, "Hands on masterclass with Head Chef Kareem", new DateTime(2026, 9, 15, 16, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-2.jpg", true, 15, 300m, "Fresh Pasta Making Class" },
                    { 3, "5 course steak dinner paired with mocktails", new DateTime(2026, 9, 20, 19, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-3.jpg", true, 30, 450m, "Italian Wine & Steak Tasting" },
                    { 4, "Soft piano classical melodies during dinner", new DateTime(2026, 9, 25, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-4.jpg", true, 60, 120m, "Classical Piano Night" },
                    { 5, "Fun baking pizza class for children", new DateTime(2026, 10, 1, 11, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-5.jpg", true, 20, 200m, "Neapolitan Pizza Workshop for Kids" },
                    { 6, "Relaxing Spanish guitar performance in Garden", new DateTime(2026, 10, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-6.jpg", true, 40, 100m, "Acoustic Guitar Evening" },
                    { 7, "Buffet featuring fresh Atlantic ocean seafood", new DateTime(2026, 10, 10, 19, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-7.jpg", true, 50, 500m, "Seafood Extravaganza Night" },
                    { 8, "Learn secrets of authentic Italian sweets", new DateTime(2026, 10, 15, 15, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-8.jpg", true, 15, 250m, "Tiramisu & Dessert Masterclass" },
                    { 9, "Explore different Arabica coffee bean origins", new DateTime(2026, 10, 20, 10, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-9.jpg", true, 25, 150m, "Barista Coffee Tasting Session" },
                    { 10, "Themed decorations, special menu and treats", new DateTime(2026, 10, 31, 18, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-10.jpg", true, 80, 220m, "Halloween Family Dinner Special" },
                    { 11, "Exclusive menu starring imported Italian truffles", new DateTime(2026, 11, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-11.jpg", true, 25, 600m, "Truffle & Mushroom Culinary Night" },
                    { 12, "Full 4 piece jazz band live performance", new DateTime(2026, 11, 10, 20, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-12.jpg", true, 70, 180m, "Jazz Quartet Live Concert" },
                    { 13, "Learn sourdough and focaccia bread baking", new DateTime(2026, 11, 15, 12, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-13.jpg", true, 12, 280m, "Artisan Bread Baking Workshop" },
                    { 14, "Outdoor live grilling station with prime meats", new DateTime(2026, 11, 20, 17, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-14.jpg", true, 90, 380m, "Barbecue & Grill Garden Festival" },
                    { 15, "Traditional roasted turkey with stuffing", new DateTime(2026, 11, 26, 18, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-15.jpg", true, 80, 420m, "Thanksgiving Dinner Buffet" },
                    { 16, "Elegant classical violin background performance", new DateTime(2026, 12, 1, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-16.jpg", true, 50, 140m, "Violin Solo Dinner Night" },
                    { 17, "Free tasting of new winter coffee and drinks", new DateTime(2026, 12, 5, 16, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-17.jpg", true, 40, 80m, "Winter Hot Beverage Launch" },
                    { 18, "Traditional festive Italian dishes and carolers", new DateTime(2026, 12, 24, 19, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-18.jpg", true, 100, 480m, "Italian Christmas Feast" },
                    { 19, "Countdown celebration with live band and champagne", new DateTime(2026, 12, 31, 21, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-19.jpg", true, 120, 750m, "New Years Eve Gala Dinner" },
                    { 20, "Relaxing morning brunch to start the new year", new DateTime(2027, 1, 1, 11, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-20.jpg", true, 60, 250m, "New Year Brunch Party" },
                    { 21, "Peaceful instrumental music in window area", new DateTime(2027, 1, 10, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-21.jpg", true, 45, 130m, "Flute & Harp Duet Evening" },
                    { 22, "Learn to create signature drinks like a bartender", new DateTime(2027, 1, 15, 17, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-22.jpg", true, 18, 220m, "Mocktail Mixology Masterclass" },
                    { 23, "Slow roasted ribeye sliced live at table", new DateTime(2027, 1, 20, 19, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-23.jpg", true, 35, 520m, "Prime Rib Roast Special Night" },
                    { 24, "Candlelight dinner setup with rose petals", new DateTime(2027, 2, 14, 19, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-24.jpg", true, 60, 550m, "Romantic Valentines Eve" },
                    { 25, "Mastering Arborio rice texture with Head Chef", new DateTime(2027, 2, 20, 15, 30, 0, 0, DateTimeKind.Unspecified), "/images/events/event-25.jpg", true, 15, 320m, "Risotto Cooking Secrets Class" },
                    { 26, "Fresh outdoor spring brunch surrounded by flowers", new DateTime(2027, 3, 5, 12, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-26.jpg", true, 70, 270m, "Spring Floral Garden Party" },
                    { 27, "Special gift for mothers and multi course menu", new DateTime(2027, 3, 21, 18, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-27.jpg", true, 90, 360m, "Mothers Day Celebration Dinner" },
                    { 28, "Unlimited tasting of 15 handcrafted gelato flavors", new DateTime(2027, 4, 1, 14, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-28.jpg", true, 100, 160m, "Handcrafted Gelato Festival" },
                    { 29, "Deep cello acoustics in main hall dining area", new DateTime(2027, 4, 15, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-29.jpg", true, 50, 150m, "Cellist Live Performance" },
                    { 30, "7 course chef surprise menu with paired beverages", new DateTime(2027, 5, 1, 20, 0, 0, 0, DateTimeKind.Unspecified), "/images/events/event-30.jpg", true, 12, 850m, "VIP Gourmet Chef Tasting Experience" }
                });

            migrationBuilder.InsertData(
                table: "Messages",
                columns: new[] { "Id", "IsRead", "MessageBody", "SenderEmail", "SenderName", "SentAt", "Subject", "UserId" },
                values: new object[,]
                {
                    { 1, true, "Can I book the VIP lounge for a birthday party of 15 people?", "dalia@example.com", "Dalia Mostafa", new DateTime(2026, 8, 1, 10, 30, 0, 0, DateTimeKind.Unspecified), "Private Event Inquiry", null },
                    { 2, true, "Do you provide outdoor catering for corporate events?", "ahmed.z@example.com", "Ahmed Zaki", new DateTime(2026, 8, 2, 11, 15, 0, 0, DateTimeKind.Unspecified), "Catering Services", null },
                    { 3, true, "We had an amazing time yesterday, special thanks to Waiter Mona!", "yasmine@example.com", "Yasmine Said", new DateTime(2026, 8, 3, 9, 0, 0, 0, DateTimeKind.Unspecified), "Feedback about dinner", null },
                    { 4, true, "Hello, do you have gluten free pasta or pizza available on menu?", "eman.s@example.com", "Eman Sabry", new DateTime(2026, 8, 4, 14, 20, 0, 0, DateTimeKind.Unspecified), "Gluten Free Options", null },
                    { 5, false, "I would like to change my guest count from 4 to 6 for tomorrow.", "karim.f@example.com", "Kareem Farouk", new DateTime(2026, 8, 5, 16, 45, 0, 0, DateTimeKind.Unspecified), "Reservation Change", null },
                    { 6, false, "Are you currently hiring experienced waitstaff or receptionists?", "noura.a@example.com", "Noura Alaa", new DateTime(2026, 8, 6, 12, 10, 0, 0, DateTimeKind.Unspecified), "Job Application Inquiry", null },
                    { 7, true, "Is valet parking service available directly in front of restaurant?", "hassan.s@example.com", "Hassan Sherif", new DateTime(2026, 8, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), "Valet Parking Request", null },
                    { 8, true, "I left a black handbag at Table 5 last night. Was it found?", "mona.t@example.com", "Mona Tarek", new DateTime(2026, 8, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), "Lost Item Inquiry", null },
                    { 9, false, "We need a table for 25 people for graduation dinner.", "ziad.k@example.com", "Ziad Khaled", new DateTime(2026, 8, 9, 15, 30, 0, 0, DateTimeKind.Unspecified), "Large Group Booking", null },
                    { 10, false, "Can you arrange flowers on table for our anniversary dinner?", "rania.f@example.com", "Rania Fouad", new DateTime(2026, 8, 10, 11, 0, 0, 0, DateTimeKind.Unspecified), "Wedding Anniversary Decor", null },
                    { 11, true, "What is the price per person for the seafood platter?", "sameh.h@example.com", "Sameh Hassan", new DateTime(2026, 8, 11, 13, 15, 0, 0, DateTimeKind.Unspecified), "Menu Price Question", null },
                    { 12, true, "Are all salad dressings vegan friendly?", "dina.r@example.com", "Dina Ragab", new DateTime(2026, 8, 12, 17, 40, 0, 0, DateTimeKind.Unspecified), "Vegan Food Options", null },
                    { 13, false, "What days of week do you have live music performances?", "omar.b@example.com", "Omar Badr", new DateTime(2026, 8, 13, 19, 0, 0, 0, DateTimeKind.Unspecified), "Live Saxophone Schedule", null },
                    { 14, false, "Can I purchase a dining gift voucher online for a friend?", "passant.n@example.com", "Passant Nabil", new DateTime(2026, 8, 14, 9, 30, 0, 0, DateTimeKind.Unspecified), "Gift Voucher Purchase", null },
                    { 15, true, "Do you have a fixed price fast service business lunch menu?", "tarek.h@example.com", "Tarek Hosny", new DateTime(2026, 8, 15, 12, 0, 0, 0, DateTimeKind.Unspecified), "Business Lunch Menu", null },
                    { 16, true, "Is the outdoor garden area wheelchair accessible?", "laila.s@example.com", "Laila Said", new DateTime(2026, 8, 16, 14, 50, 0, 0, DateTimeKind.Unspecified), "Wheelchair Accessibility", null },
                    { 17, false, "Are garden tables equipped with heaters during evening?", "mostafa.g@example.com", "Mostafa Gamal", new DateTime(2026, 8, 17, 16, 10, 0, 0, DateTimeKind.Unspecified), "Outdoor Seating Heater", null },
                    { 18, false, "Is there a fee if we bring our own birthday cake?", "soha.f@example.com", "Soha Farouk", new DateTime(2026, 8, 18, 11, 25, 0, 0, DateTimeKind.Unspecified), "Cake Bring In Policy", null },
                    { 19, true, "We distribute premium imported Italian cheeses and cured meats.", "hazem.h@example.com", "Hazem Hamdy", new DateTime(2026, 8, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), "Supplier Partnership", null },
                    { 20, true, "The Ribeye steak was cooked to absolute perfection tonight!", "nevin.s@example.com", "Nevin Samy", new DateTime(2026, 8, 20, 22, 15, 0, 0, DateTimeKind.Unspecified), "Compliment to Chef", null },
                    { 21, true, "What time do you open for Friday brunch?", "ehab.a@example.com", "Ehab Adel", new DateTime(2026, 8, 21, 8, 0, 0, 0, DateTimeKind.Unspecified), "Opening Hours Friday", null },
                    { 22, false, "Is there an indoor kids play area or entertainment?", "mariam.r@example.com", "Mariam Refaat", new DateTime(2026, 8, 22, 13, 0, 0, 0, DateTimeKind.Unspecified), "Kids Play Area", null },
                    { 23, false, "Do you organize private pasta cooking classes for couples?", "wael.s@example.com", "Wael Saber", new DateTime(2026, 8, 23, 15, 20, 0, 0, DateTimeKind.Unspecified), "Private Cooking Class", null },
                    { 24, true, "I am severely allergic to peanut oil. Is it used in kitchen?", "ghada.y@example.com", "Ghada Youssef", new DateTime(2026, 8, 24, 17, 0, 0, 0, DateTimeKind.Unspecified), "Food Allergy Warning", null },
                    { 25, false, "Does Pato offer discounts for company employee ID holders?", "amr.m@example.com", "Amr Magdy", new DateTime(2026, 8, 25, 11, 45, 0, 0, DateTimeKind.Unspecified), "Corporate Discount", null },
                    { 26, false, "Can we hold our table reservation for 30 minutes if late?", "reem.h@example.com", "Reem Hassan", new DateTime(2026, 8, 26, 19, 10, 0, 0, DateTimeKind.Unspecified), "Table Reservation Delay", null },
                    { 27, true, "Do you serve shisha in the outdoor garden area?", "khaled.f@example.com", "Khaled Fathy", new DateTime(2026, 8, 27, 20, 0, 0, 0, DateTimeKind.Unspecified), "Shisha Service Question", null },
                    { 28, false, "Can we bring a professional photographer for a dinner shoot?", "salma.k@example.com", "Salma Kamel", new DateTime(2026, 8, 28, 14, 30, 0, 0, DateTimeKind.Unspecified), "Photography Permit", null },
                    { 29, true, "Do you accept American Express credit cards?", "mahmoud.r@example.com", "Mahmoud Reda", new DateTime(2026, 8, 29, 16, 0, 0, 0, DateTimeKind.Unspecified), "Payment Methods", null },
                    { 30, false, "When will tickets for New Year Eve dinner be available?", "engy.s@example.com", "Engy Sameh", new DateTime(2026, 8, 30, 18, 45, 0, 0, DateTimeKind.Unspecified), "New Year Event Tickets", null }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CustomerName", "IsApproved", "Rating", "ReviewDate", "UserId" },
                values: new object[,]
                {
                    { 21, "Wonderful experience for dinner date.", "George Habib", true, 5, new DateTime(2026, 8, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 22, "Nice ambience and polite waiters.", "Mariam Badr", true, 4, new DateTime(2026, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 23, "Truffle fries are addicting!", "Sherif Nader", true, 5, new DateTime(2026, 8, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 24, "A bit expensive but food quality is good.", "Dina Fathi", true, 3, new DateTime(2026, 8, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 25, "Burger patty was juicy and fresh.", "Adham Galal", true, 5, new DateTime(2026, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 26, "Best risotto I have tasted in Cairo.", "Mona Saber", true, 5, new DateTime(2026, 8, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 27, "Will definitely visit again next week.", "Hazem Alaa", true, 4, new DateTime(2026, 8, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 28, "High quality food presentation.", "Sahar Essam", true, 5, new DateTime(2026, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 29, "Rude waiter at door.", "Karim Raafat", false, 1, new DateTime(2026, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), null },
                    { 30, "Pistachio gelato is incredible!", "Engy Shawky", true, 5, new DateTime(2026, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null }
                });

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "Id", "Capacity", "IsActive", "LocationArea", "TableNumber" },
                values: new object[,]
                {
                    { 1, 2, true, "Main Hall", "T-01" },
                    { 2, 2, true, "Main Hall", "T-02" },
                    { 3, 2, true, "Main Hall", "T-03" },
                    { 4, 4, true, "Main Hall", "T-04" },
                    { 5, 4, true, "Main Hall", "T-05" },
                    { 6, 4, true, "Window View", "T-06" },
                    { 7, 4, true, "Window View", "T-07" },
                    { 8, 6, true, "Window View", "T-08" },
                    { 9, 6, true, "Window View", "T-09" },
                    { 10, 8, true, "Family Corner", "T-10" },
                    { 11, 8, true, "Family Corner", "T-11" },
                    { 12, 10, true, "Family Corner", "T-12" },
                    { 13, 2, true, "Outdoor Terrace", "T-13" },
                    { 14, 2, true, "Outdoor Terrace", "T-14" },
                    { 15, 4, true, "Outdoor Terrace", "T-15" },
                    { 16, 4, true, "Outdoor Terrace", "T-16" },
                    { 17, 6, true, "Outdoor Garden", "T-17" },
                    { 18, 6, true, "Outdoor Garden", "T-18" },
                    { 19, 8, true, "Outdoor Garden", "T-19" },
                    { 20, 8, true, "Outdoor Garden", "T-20" },
                    { 21, 6, true, "VIP Lounge", "VIP-01" },
                    { 22, 6, true, "VIP Lounge", "VIP-02" },
                    { 23, 10, true, "VIP Lounge", "VIP-03" },
                    { 24, 12, true, "VIP Lounge", "VIP-04" },
                    { 25, 15, true, "VIP Lounge", "VIP-05" },
                    { 26, 2, true, "Bar Lounge", "T-21" },
                    { 27, 2, true, "Bar Lounge", "T-22" },
                    { 28, 4, true, "Bar Lounge", "T-23" },
                    { 29, 4, true, "Roof Garden", "T-24" },
                    { 30, 6, true, "Roof Garden", "T-25" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FullName", "PasswordHash", "PhoneNumber", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@patorestaurant.com", "Admin Pato", "admin123", "01000000001", "Admin" },
                    { 2, new DateTime(2026, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "kareem.y@patorestaurant.com", "Kareem Youssef", "emp123", "01000000002", "Employee" },
                    { 3, new DateTime(2026, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "mona.i@patorestaurant.com", "Mona Ibrahim", "emp123", "01000000003", "Employee" },
                    { 4, new DateTime(2026, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "hassan.t@patorestaurant.com", "Hassan Tarek", "emp123", "01000000004", "Employee" },
                    { 5, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "rania.n@patorestaurant.com", "Rania Nabil", "emp123", "01000000005", "Employee" },
                    { 6, new DateTime(2026, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "eslam.m@patorestaurant.com", "Eslam Mahmoud", "emp123", "01000000006", "Employee" },
                    { 7, new DateTime(2026, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "dalia.f@patorestaurant.com", "Dalia Fouad", "emp123", "01000000007", "Employee" },
                    { 8, new DateTime(2026, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "mostafa.a@patorestaurant.com", "Mostafa Ali", "emp123", "01000000008", "Employee" },
                    { 9, new DateTime(2026, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "aya.h@patorestaurant.com", "Aya Hassan", "emp123", "01000000009", "Employee" },
                    { 10, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "yasser.o@patorestaurant.com", "Yasser Omar", "emp123", "01000000010", "Employee" },
                    { 11, new DateTime(2026, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.ahmed@gmail.com", "Sarah Ahmed", "user123", "01110000011", "Customer" },
                    { 12, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "m.ali@yahoo.com", "Mohamed Ali", "user123", "01110000012", "Customer" },
                    { 13, new DateTime(2026, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.h@outlook.com", "Omar Hassan", "user123", "01110000013", "Customer" },
                    { 14, new DateTime(2026, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "nour.m@gmail.com", "Nour Mahmoud", "user123", "01110000014", "Customer" },
                    { 15, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "tarek.z@yahoo.com", "Tarek Zaki", "user123", "01110000015", "Customer" },
                    { 16, new DateTime(2026, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "amr.k@gmail.com", "Amr Khaled", "user123", "01110000016", "Customer" },
                    { 17, new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "dalia.m@outlook.com", "Dalia Mostafa", "user123", "01110000017", "Customer" },
                    { 18, new DateTime(2026, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.z@gmail.com", "Ahmed Zaki", "user123", "01110000018", "Customer" },
                    { 19, new DateTime(2026, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "yasmine.s@yahoo.com", "Yasmine Said", "user123", "01110000019", "Customer" },
                    { 20, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "hany.s@gmail.com", "Hany Sameh", "user123", "01110000020", "Customer" },
                    { 21, new DateTime(2026, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "eman.k@outlook.com", "Eman Khaled", "user123", "01110000021", "Customer" },
                    { 22, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "samy.r@gmail.com", "Samy Reda", "user123", "01110000022", "Customer" },
                    { 23, new DateTime(2026, 1, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), "salma.s@yahoo.com", "Salma Sherif", "user123", "01110000023", "Customer" },
                    { 24, new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "wael.m@gmail.com", "Wael Magdy", "user123", "01110000024", "Customer" },
                    { 25, new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "nevin.g@outlook.com", "Nevin Gamal", "user123", "01110000025", "Customer" },
                    { 26, new DateTime(2026, 1, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), "khaled.s@gmail.com", "Khaled Said", "user123", "01110000026", "Customer" },
                    { 27, new DateTime(2026, 1, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "reem.a@yahoo.com", "Reem Adel", "user123", "01110000027", "Customer" },
                    { 28, new DateTime(2026, 1, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "sherif.h@gmail.com", "Sherif Hamdy", "user123", "01110000028", "Customer" },
                    { 29, new DateTime(2026, 1, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "heba.m@outlook.com", "Heba Mahmoud", "user123", "01110000029", "Customer" },
                    { 30, new DateTime(2026, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "mahmoud.h@gmail.com", "Mahmoud Hassan", "user123", "01110000030", "Customer" }
                });

            migrationBuilder.InsertData(
                table: "Blogs",
                columns: new[] { "Id", "AuthorId", "Content", "ImageUrl", "IsPublished", "PublishedDate", "Slug", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Making fresh pasta requires premium semolina flour and precise egg ratios...", "/images/blog/blog-1.jpg", true, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "secrets-of-perfect-homemade-pasta", "The Secrets of Perfect Homemade Pasta" },
                    { 2, 1, "From Ribeye to Tenderloin, knowing the internal temperatures is key...", "/images/blog/blog-2.jpg", true, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "understanding-steak-cuts-and-temperatures", "Understanding Steak Cuts and Temperatures" },
                    { 3, 1, "Fermenting dough for 48 hours creates the lightest, crispest crust...", "/images/blog/blog-3.jpg", true, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "art-of-neapolitan-pizza-dough", "The Art of Neapolitan Pizza Dough" },
                    { 4, 1, "Extra virgin olive oil adds rich fruity notes to fresh dishes...", "/images/blog/blog-4.jpg", true, new DateTime(2026, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "why-italian-olive-oil-matters", "Why Italian Olive Oil Matters in Cooking" },
                    { 5, 1, "Originating in Veneto, Tiramisu literally means pick me up...", "/images/blog/blog-5.jpg", true, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "history-of-classic-tiramisu", "History of the Classic Tiramisu Dessert" },
                    { 6, 1, "Partnering with local farms guarantees fresh produce every morning...", "/images/blog/blog-6.jpg", true, new DateTime(2026, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "how-we-source-organic-vegetables", "How We Source Organic Local Vegetables" },
                    { 7, 1, "Dark roast espressos naturally complement sweet buttery croissants...", "/images/blog/blog-7.jpg", true, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "pairing-specialty-coffee-with-pastries", "Pairing Specialty Coffee with Pastries" },
                    { 8, 1, "Basil, oregano, thyme, rosemary and sage form the backbone of taste...", "/images/blog/blog-8.jpg", true, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "top-5-fresh-herbs-mediterranean-flavor", "Top 5 Fresh Herbs for Mediterranean Flavor" },
                    { 9, 1, "High heat cooking at 450C locks in moisture while charring crusts...", "/images/blog/blog-9.jpg", true, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "magic-of-wood-fired-ovens", "The Magic of Wood-Fired Ovens" },
                    { 10, 1, "Mastering julienne, chiffonade and dice techniques speeds up prep...", "/images/blog/blog-10.jpg", true, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "essential-knife-skills-fine-dining", "Essential Knife Skills in Fine Dining" },
                    { 11, 1, "Soft lighting, acoustic music and spacious seating define ambient dining...", "/images/blog/blog-11.jpg", true, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "designing-romantic-restaurant-atmosphere", "Designing a Romantic Restaurant Atmosphere" },
                    { 12, 1, "We only source fish certified by sustainable marine organizations...", "/images/blog/blog-12.jpg", true, new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "sustainable-seafood-practices-pato", "Sustainable Seafood Practices at Pato" },
                    { 13, 1, "Combining passion fruit, mint and soda creates refreshing beverages...", "/images/blog/blog-13.jpg", true, new DateTime(2026, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "crafting-fresh-fruit-mocktails-summer", "Crafting Fresh Fruit Mocktails for Summer" },
                    { 14, 1, "Slowly adding hot broth while stirring releases arborio starches...", "/images/blog/blog-14.jpg", true, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "story-behind-signature-risotto", "The Story Behind Our Signature Risotto" },
                    { 15, 1, "Our large family platters bring people together around great food...", "/images/blog/blog-15.jpg", true, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "hosting-family-celebrations-pato", "Hosting Family Celebrations at Pato" },
                    { 16, 1, "Dry aging concentrates flavors and breaks down muscle fibers...", "/images/blog/blog-16.jpg", true, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "why-aged-beef-tastes-superior", "Why Aged Beef Tastes So Superior" },
                    { 17, 1, "Parmigiano Reggiano, Pecorino, Gorgonzola and fresh Mozzarella...", "/images/blog/blog-17.jpg", true, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "guide-authentic-italian-cheeses", "Guide to Authentic Italian Cheeses" },
                    { 18, 1, "Enjoying high quality proteins with roasted low carb vegetables...", "/images/blog/blog-18.jpg", true, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "benefits-keto-friendly-dining-options", "Benefits of Keto Friendly Dining Options" },
                    { 19, 1, "A quick look into how our kitchen team handles high volume rush hours...", "/images/blog/blog-19.jpg", true, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "behind-scenes-pato-main-kitchen", "Behind the Scenes in Pato Main Kitchen" },
                    { 20, 1, "Visual presentation elevates simple ingredients into culinary art...", "/images/blog/blog-20.jpg", true, new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "mastering-art-of-plating-food", "Mastering the Art of Plating Food" },
                    { 21, 1, "Enjoying dinner under the stars surrounded by natural greenery...", "/images/blog/blog-21.jpg", true, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "outdoor-garden-dining-experience", "Outdoor Garden Dining Experience" },
                    { 22, 1, "Rich in omega 3s, healthy fats and antioxidant vegetables...", "/images/blog/blog-22.jpg", true, new DateTime(2026, 4, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "health-benefits-mediterranean-diet", "Health Benefits of Mediterranean Diet" },
                    { 23, 1, "Using fresh whole milk and natural pistachio paste for creamiest gelato...", "/images/blog/blog-23.jpg", true, new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "preparing-house-made-gelato-flavors", "Preparing House Made Gelato Flavors" },
                    { 24, 1, "High altitude beans offer complex floral and chocolate tasting notes...", "/images/blog/blog-24.jpg", true, new DateTime(2026, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "selecting-best-arabica-coffee-beans", "Selecting the Best Arabica Coffee Beans" },
                    { 25, 1, "VIP lounge rooms offer privacy and customized multi course menus...", "/images/blog/blog-25.jpg", true, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "creating-memorable-corporate-dinners", "Creating Memorable Corporate Business Dinners" },
                    { 26, 1, "Vegan dishes can be as rich and satisfying as traditional recipes...", "/images/blog/blog-26.jpg", true, new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "rise-of-plant-based-gourmet-meals", "The Rise of Plant Based Gourmet Meals" },
                    { 27, 1, "A small shaving of fresh truffle transforms pasta and risotto instantly...", "/images/blog/blog-27.jpg", true, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "cooking-with-fresh-black-truffles", "Cooking with Fresh Black Truffles" },
                    { 28, 1, "Attentive, friendly and knowledgeable service is our top priority...", "/images/blog/blog-28.jpg", true, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "how-we-train-waitstaff-service-standard", "How We Train Our Waitstaff Service Standard" },
                    { 29, 1, "Pumpkin ravioli, braised short ribs and spiced lattes coming soon...", "/images/blog/blog-29.jpg", true, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "autumn-seasonal-menu-sneak-peek", "Autumn Seasonal Menu Sneak Peek" },
                    { 30, 1, "Thanking all our loyal guests for joining us on this culinary journey...", "/images/blog/blog-30.jpg", true, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "celebrating-5-years-excellence-pato", "Celebrating 5 Years of Excellence at Pato" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "FullName", "HireDate", "IsActive", "JobTitle", "Salary", "Shift", "UserId" },
                values: new object[,]
                {
                    { 1, "Admin Pato", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "General Manager", 25000m, "Morning", 1 },
                    { 2, "Kareem Youssef", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Head Chef", 18000m, "Morning", 2 },
                    { 3, "Mona Ibrahim", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Head Waiter", 9000m, "Evening", 3 },
                    { 4, "Hassan Tarek", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Sous Chef", 12000m, "Evening", 4 },
                    { 5, "Rania Nabil", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Receptionist", 8000m, "Morning", 5 },
                    { 6, "Eslam Mahmoud", new DateTime(2025, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Pastry Chef", 11000m, "Morning", 6 },
                    { 7, "Dalia Fouad", new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Accountant", 10000m, "Morning", 7 },
                    { 8, "Mostafa Ali", new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Barista", 7500m, "Evening", 8 },
                    { 9, "Aya Hassan", new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Waitress", 6500m, "Morning", 9 },
                    { 10, "Yasser Omar", new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Cleaner Lead", 5500m, "Night", 10 }
                });

            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "IsAvailable", "IsSpecial", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Rich mushroom broth with fresh herbs", "/images/menu/soup.jpg", true, false, "Creamy Wild Mushroom Soup", 110m },
                    { 2, 2, "Toasted sourdough with basil and tomatoes", "/images/menu/bruschetta.jpg", true, false, "Bruschetta Pomodoro", 95m },
                    { 3, 3, "Crispy squid served with marinara dip", "/images/menu/calamari.jpg", true, true, "Fried Calamari Rings", 180m },
                    { 4, 4, "Romaine lettuce, parmesan, grilled chicken", "/images/menu/caesar.jpg", true, false, "Chicken Caesar Salad", 160m },
                    { 5, 5, "Fresh pasta in rich parmesan cream sauce", "/images/menu/fettuccine.jpg", true, false, "Fettuccine Alfredo", 230m },
                    { 6, 5, "Classic minced beef tomato sauce pasta", "/images/menu/spaghetti.jpg", true, false, "Spaghetti Bolognese", 210m },
                    { 7, 6, "San Marzano tomatoes, mozzarella, basil", "/images/menu/margherita.jpg", true, false, "Pizza Margherita", 190m },
                    { 8, 6, "Spicy beef pepperoni with extra mozzarella", "/images/menu/pepperoni.jpg", true, true, "Pizza Pepperoni", 240m },
                    { 9, 7, "Arborio rice with black truffle paste", "/images/menu/risotto.jpg", true, true, "Truffle Mushroom Risotto", 290m },
                    { 10, 8, "Aged beef served with rosemary butter", "/images/menu/steak.jpg", true, true, "Grilled Prime Ribeye 300g", 480m },
                    { 11, 8, "Tender beef with pepper mushroom sauce", "/images/menu/tenderloin.jpg", true, true, "Beef Tenderloin Fillet", 520m },
                    { 12, 9, "Marinated chicken breast with roasted veggies", "/images/menu/chicken.jpg", true, false, "Grilled Herb Chicken", 260m },
                    { 13, 10, "Pan-seared salmon with lemon cream sauce", "/images/menu/salmon.jpg", true, true, "Atlantic Salmon Fillet", 420m },
                    { 14, 10, "Marinated shrimp with garlic butter", "/images/menu/shrimp.jpg", true, true, "Jumbo Grilled Shrimp", 460m },
                    { 15, 11, "Angus beef patty with truffle mayo and cheddar", "/images/menu/burger.jpg", true, false, "Pato Truffle Burger", 220m },
                    { 16, 12, "Grilled chicken, pesto sauce, and mozzarella", "/images/menu/panini.jpg", true, false, "Chicken Panini", 150m },
                    { 17, 13, "Juicy mini beef burger served with fries", "/images/menu/kids-burger.jpg", true, false, "Kids Mini Burger & Fries", 110m },
                    { 18, 14, "Crispy French fries with truffle oil", "/images/menu/fries.jpg", true, false, "Truffle Parmesan Fries", 85m },
                    { 19, 15, "Espresso soaked ladyfingers with mascarpone", "/images/menu/tiramisu.jpg", true, true, "Classic Tiramisu", 130m },
                    { 20, 16, "Warm chocolate cake with vanilla ice cream", "/images/menu/lava-cake.jpg", true, true, "Chocolate Lava Cake", 145m },
                    { 21, 17, "Artisan Italian pistachio ice cream", "/images/menu/gelato.jpg", true, false, "Pistachio Gelato Cup", 90m },
                    { 22, 18, "Rich dark roast Italian espresso", "/images/menu/espresso.jpg", true, false, "Double Espresso", 50m },
                    { 23, 18, "Espresso topped with foamed milk", "/images/menu/cappuccino.jpg", true, false, "Cappuccino", 65m },
                    { 24, 19, "Espresso mixed with condensed milk", "/images/menu/latte.jpg", true, false, "Spanish Hot Latte", 75m },
                    { 25, 20, "Cold coffee with milk and caramel drizzle", "/images/menu/iced-caramel.jpg", true, false, "Iced Caramel Macchiato", 80m },
                    { 26, 21, "Squeezed 100% natural orange juice", "/images/menu/orange.jpg", true, false, "Fresh Orange Juice", 60m },
                    { 27, 22, "Mint, lime, passion fruit pulp, soda", "/images/menu/mojito.jpg", true, true, "Passion Fruit Mojito", 85m },
                    { 28, 23, "Blended fresh strawberries, banana, yogurt", "/images/menu/smoothie.jpg", true, false, "Strawberry Banana Smoothie", 75m },
                    { 29, 25, "Poached eggs, smoked turkey, hollandaise", "/images/menu/eggs.jpg", true, false, "Pato Eggs Benedict", 170m },
                    { 30, 26, "Pan roasted lamb chops with mint gravy", "/images/menu/lamb.jpg", true, true, "Chef Special Lamb Cutlets", 560m }
                });

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "CreatedAt", "CustomerEmail", "CustomerName", "CustomerPhone", "EndTime", "GuestCount", "ReservationDate", "SpecialNotes", "StartTime", "Status", "TableId", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "sarah.ahmed@gmail.com", "Sarah Ahmed", "01110000011", new TimeSpan(0, 20, 0, 0, 0), 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Window seat preferred", new TimeSpan(0, 18, 0, 0, 0), 2, 6, 11 },
                    { 2, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "m.ali@yahoo.com", "Mohamed Ali", "01110000012", new TimeSpan(0, 21, 0, 0, 0), 4, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Needs baby high chair", new TimeSpan(0, 19, 0, 0, 0), 1, 4, 12 },
                    { 3, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "omar.h@outlook.com", "Omar Hassan", "01110000013", new TimeSpan(0, 22, 0, 0, 0), 6, new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Birthday cake setup", new TimeSpan(0, 20, 0, 0, 0), 2, 8, 13 },
                    { 4, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "nour.m@gmail.com", "Nour Mahmoud", "01110000014", new TimeSpan(0, 23, 0, 0, 0), 10, new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Business dinner in VIP", new TimeSpan(0, 21, 0, 0, 0), 2, 23, 14 },
                    { 5, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "tarek.z@yahoo.com", "Tarek Zaki", "01110000015", new TimeSpan(0, 16, 0, 0, 0), 2, new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 14, 0, 0, 0), 4, 1, 15 },
                    { 6, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "amr.k@gmail.com", "Amr Khaled", "01110000016", new TimeSpan(0, 21, 30, 0, 0), 4, new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cancelled by phone", new TimeSpan(0, 19, 30, 0, 0), 3, 15, 16 },
                    { 7, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "dalia.m@outlook.com", "Dalia Mostafa", "01110000017", new TimeSpan(0, 22, 0, 0, 0), 8, new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), "Outdoor garden area", new TimeSpan(0, 20, 0, 0, 0), 2, 19, 17 },
                    { 8, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "ahmed.z@gmail.com", "Ahmed Zaki", "01110000018", new TimeSpan(0, 20, 0, 0, 0), 2, new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 18, 0, 0, 0), 1, 2, 18 },
                    { 9, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "yasmine.s@yahoo.com", "Yasmine Said", "01110000019", new TimeSpan(0, 21, 0, 0, 0), 5, new DateTime(2026, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Quiet corner table", new TimeSpan(0, 19, 0, 0, 0), 2, 9, 19 },
                    { 10, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "hany.s@gmail.com", "Hany Sameh", "01110000020", new TimeSpan(0, 23, 0, 0, 0), 12, new DateTime(2026, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Large family celebration", new TimeSpan(0, 21, 0, 0, 0), 2, 24, 20 },
                    { 11, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "eman.k@outlook.com", "Eman Khaled", "01110000021", new TimeSpan(0, 15, 0, 0, 0), 3, new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 13, 0, 0, 0), 1, 5, 21 },
                    { 12, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "samy.r@gmail.com", "Samy Reda", "01110000022", new TimeSpan(0, 22, 30, 0, 0), 2, new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anniversary celebration", new TimeSpan(0, 20, 30, 0, 0), 2, 13, 22 },
                    { 13, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "salma.s@yahoo.com", "Salma Sherif", "01110000023", new TimeSpan(0, 19, 0, 0, 0), 4, new DateTime(2026, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 17, 0, 0, 0), 2, 16, 23 },
                    { 14, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "wael.m@gmail.com", "Wael Magdy", "01110000024", new TimeSpan(0, 21, 0, 0, 0), 6, new DateTime(2026, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Terrace area preferred", new TimeSpan(0, 19, 0, 0, 0), 1, 17, 24 },
                    { 15, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "nevin.g@outlook.com", "Nevin Gamal", "01110000025", new TimeSpan(0, 22, 0, 0, 0), 2, new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 20, 0, 0, 0), 2, 3, 25 },
                    { 16, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "khaled.s@gmail.com", "Khaled Said", "01110000026", new TimeSpan(0, 23, 30, 0, 0), 8, new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Roof garden booking", new TimeSpan(0, 21, 30, 0, 0), 2, 30, 26 },
                    { 17, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "reem.a@yahoo.com", "Reem Adel", "01110000027", new TimeSpan(0, 20, 30, 0, 0), 4, new DateTime(2026, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 18, 30, 0, 0), 1, 7, 27 },
                    { 18, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "sherif.h@gmail.com", "Sherif Hamdy", "01110000028", new TimeSpan(0, 22, 0, 0, 0), 15, new DateTime(2026, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Private corporate VIP party", new TimeSpan(0, 20, 0, 0, 0), 2, 25, 28 },
                    { 19, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "heba.m@outlook.com", "Heba Mahmoud", "01110000029", new TimeSpan(0, 21, 0, 0, 0), 2, new DateTime(2026, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 19, 0, 0, 0), 2, 14, 29 },
                    { 20, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "mahmoud.h@gmail.com", "Mahmoud Hassan", "01110000030", new TimeSpan(0, 23, 0, 0, 0), 6, new DateTime(2026, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 21, 0, 0, 0), 4, 18, 30 },
                    { 21, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "faten@guest.com", "Faten Nabil", "01200000021", new TimeSpan(0, 17, 0, 0, 0), 4, new DateTime(2026, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 15, 0, 0, 0), 2, 11, null },
                    { 22, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "mostafa@guest.com", "Mostafa Elsayed", "01200000022", new TimeSpan(0, 21, 0, 0, 0), 2, new DateTime(2026, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 19, 0, 0, 0), 1, 26, null },
                    { 23, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "rania@guest.com", "Rania Kamal", "01200000023", new TimeSpan(0, 22, 0, 0, 0), 3, new DateTime(2026, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 20, 0, 0, 0), 2, 28, null },
                    { 24, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "hassan@guest.com", "Hassan Alfy", "01200000024", new TimeSpan(0, 23, 0, 0, 0), 8, new DateTime(2026, 9, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 21, 0, 0, 0), 2, 20, null },
                    { 25, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "noura@guest.com", "Noura Youssef", "01200000025", new TimeSpan(0, 20, 0, 0, 0), 2, new DateTime(2026, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 18, 0, 0, 0), 3, 27, null },
                    { 26, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "ibrahim@guest.com", "Ibrahim Samir", "01200000026", new TimeSpan(0, 21, 30, 0, 0), 4, new DateTime(2026, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 19, 30, 0, 0), 2, 29, null },
                    { 27, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "passant@guest.com", "Passant Adel", "01200000027", new TimeSpan(0, 22, 0, 0, 0), 6, new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 20, 0, 0, 0), 1, 21, null },
                    { 28, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "karim@guest.com", "Karim Badr", "01200000028", new TimeSpan(0, 23, 0, 0, 0), 10, new DateTime(2026, 9, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 21, 0, 0, 0), 2, 12, null },
                    { 29, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "mai@guest.com", "Mai Sherif", "01200000029", new TimeSpan(0, 21, 0, 0, 0), 2, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 19, 0, 0, 0), 2, 10, null },
                    { 30, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "ehab@guest.com", "Ehab Hamdy", "01200000030", new TimeSpan(0, 22, 30, 0, 0), 5, new DateTime(2026, 9, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new TimeSpan(0, 20, 30, 0, 0), 2, 22, null }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CustomerName", "IsApproved", "Rating", "ReviewDate", "UserId" },
                values: new object[,]
                {
                    { 1, "Exceptional steak and atmosphere! Highly recommended.", "Sarah Ahmed", true, 5, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 2, "Great food, but waiting time was a bit long.", "Mohamed Ali", true, 4, new DateTime(2026, 8, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 3, "The molten cake is out of this world!", "Omar Hassan", true, 5, new DateTime(2026, 8, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 4, "Best Italian restaurant in town!", "Nour Mahmoud", true, 5, new DateTime(2026, 8, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 5, "Food was warm, not hot.", "Tarek Zaki", true, 3, new DateTime(2026, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 6, "Friendly staff and clean environment.", "Amr Khaled", true, 5, new DateTime(2026, 8, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 16 },
                    { 7, "Loved the outdoor garden seating!", "Dalia Mostafa", true, 5, new DateTime(2026, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 17 },
                    { 8, "Pizza crust was super crispy and fresh.", "Ahmed Zaki", true, 4, new DateTime(2026, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 18 },
                    { 9, "Passion fruit mojito was very refreshing.", "Yasmine Said", true, 5, new DateTime(2026, 8, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 19 },
                    { 10, "Table placement was too noisy.", "Hany Sameh", false, 2, new DateTime(2026, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 20 },
                    { 11, "Fettuccine alfredo sauce was creamy perfection.", "Eman Khaled", true, 5, new DateTime(2026, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 21 },
                    { 12, "Good portion size for price.", "Samy Reda", true, 4, new DateTime(2026, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 22 },
                    { 13, "Celebrated my birthday here, amazing experience!", "Salma Sherif", true, 5, new DateTime(2026, 8, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 23 },
                    { 14, "Ribeye steak cooked exactly to medium rare.", "Wael Magdy", true, 5, new DateTime(2026, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 24 },
                    { 15, "Tiramisu tasted very authentic.", "Nevin Gamal", true, 4, new DateTime(2026, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 25 },
                    { 16, "Roof garden view at night is gorgeous.", "Khaled Said", true, 5, new DateTime(2026, 8, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 26 },
                    { 17, "Fast service despite full tables.", "Reem Adel", true, 5, new DateTime(2026, 8, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 27 },
                    { 18, "VIP lounge service was top notch.", "Sherif Hamdy", true, 5, new DateTime(2026, 8, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 28 },
                    { 19, "Great coffee selection for breakfast.", "Heba Mahmoud", true, 4, new DateTime(2026, 8, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 29 },
                    { 20, "Salmon fillet was tender and delicious.", "Mahmoud Hassan", true, 5, new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 30 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_AuthorId",
                table: "Blogs",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_UserId",
                table: "Employees",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_CategoryId",
                table: "MenuItems",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_UserId",
                table: "Messages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_TableId",
                table: "Reservations",
                column: "TableId");

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_UserId",
                table: "Reservations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Blogs");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "MenuItems");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Reservations");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Tables");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
