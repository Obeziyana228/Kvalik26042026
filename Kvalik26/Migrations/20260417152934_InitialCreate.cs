using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kvalik26.Migrations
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Collections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collections", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Qualifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Level = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Qualifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CollectionId = table.Column<int>(type: "integer", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Services_Collections_CollectionId",
                        column: x => x.CollectionId,
                        principalTable: "Collections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<int>(type: "integer", nullable: false),
                    FirstName = table.Column<string>(type: "text", nullable: false),
                    LastName = table.Column<string>(type: "text", nullable: false),
                    Login = table.Column<string>(type: "text", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Balance = table.Column<decimal>(type: "numeric", nullable: false, defaultValue: 0m),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Masters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    QualificationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Masters_Qualifications_QualificationId",
                        column: x => x.QualificationId,
                        principalTable: "Qualifications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Masters_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    MasterId = table.Column<int>(type: "integer", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: false),
                    ScheduledAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Masters_MasterId",
                        column: x => x.MasterId,
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MasterServices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MasterId = table.Column<int>(type: "integer", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MasterServices_Masters_MasterId",
                        column: x => x.MasterId,
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MasterServices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QualificationRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    MasterId = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false, defaultValue: "pending"),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QualificationRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QualificationRequests_Masters_MasterId",
                        column: x => x.MasterId,
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ServiceId = table.Column<int>(type: "integer", nullable: true),
                    MasterId = table.Column<int>(type: "integer", nullable: true),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    Comment = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Masters_MasterId",
                        column: x => x.MasterId,
                        principalTable: "Masters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Reviews_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "QueueEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BookingId = table.Column<int>(type: "integer", nullable: false),
                    QueueNumber = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QueueEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_QueueEntries_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Кастомизация" },
                    { 2, "Создание косплея" },
                    { 3, "Праздничные услуги" }
                });

            migrationBuilder.InsertData(
                table: "Collections",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Аниме" },
                    { 2, "Новый год" },
                    { 3, "Хэллоуин" },
                    { 4, "Киберпанк" },
                    { 5, "Нуар" }
                });

            migrationBuilder.InsertData(
                table: "Qualifications",
                columns: new[] { "Id", "Level", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Стажёр lv1" },
                    { 2, 2, "Мастер lv2" },
                    { 3, 3, "Старший мастер lv3" },
                    { 4, 4, "Эксперт lv4" },
                    { 5, 5, "Гранд-мастер lv5" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "user" },
                    { 2, "master" },
                    { 3, "moderator" },
                    { 4, "admin" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "CategoryId", "CollectionId", "Description", "Name", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 2, 1, "Создание костюма Наруто", "Косплей Наруто", 3500m, new DateTime(2024, 1, 15, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 1, 1, "Кастомизация меча в аниме-стиле", "Кастом меч аниме", 2000m, new DateTime(2024, 2, 1, 12, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, 3, 2, "Костюм Деда Мороза", "Новогодний Дед Мороз", 4000m, new DateTime(2024, 3, 10, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 4, 3, 2, "Костюм Снегурочки", "Снегурочка", 3800m, new DateTime(2024, 3, 11, 9, 0, 0, 0, DateTimeKind.Utc) },
                    { 5, 3, 3, "Костюм ведьмы на Хэллоуин", "Хэллоуин ведьма", 2500m, new DateTime(2024, 4, 5, 14, 0, 0, 0, DateTimeKind.Utc) },
                    { 6, 1, 3, "Декоративная тыква на Хэллоуин", "Кастом тыква", 1200m, new DateTime(2024, 4, 6, 11, 0, 0, 0, DateTimeKind.Utc) },
                    { 7, 2, 4, "Костюм персонажа V из Cyberpunk 2077", "Киберпанк V", 6000m, new DateTime(2024, 5, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 8, 1, 4, "Декоративный кибер-протез", "Кастом кибер-протез", 4500m, new DateTime(2024, 5, 15, 16, 0, 0, 0, DateTimeKind.Utc) },
                    { 9, 2, 5, "Костюм детектива в стиле нуар", "Нуар детектив", 3200m, new DateTime(2024, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc) },
                    { 10, 1, 5, "Кастомизация шляпы в стиле нуар", "Кастом шляпа нуар", 1800m, new DateTime(2024, 6, 10, 12, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "FirstName", "LastName", "Login", "PasswordHash", "RoleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Админ", "Системный", "admin", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 4 },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Модератор", "Первый", "moderator1", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 3 },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Иван", "Петров", "master1", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 2 },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Мария", "Сидорова", "master2", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 2 },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Алексей", "Козлов", "master3", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 2 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Balance", "CreatedAt", "FirstName", "LastName", "Login", "PasswordHash", "RoleId" },
                values: new object[,]
                {
                    { 6, 5000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Анна", "Иванова", "user1", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 1 },
                    { 7, 3000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Дмитрий", "Смирнов", "user2", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 1 },
                    { 8, 7500m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Елена", "Новикова", "user3", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 1 },
                    { 9, 1500m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Сергей", "Морозов", "user4", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 1 },
                    { 10, 10000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Ольга", "Волкова", "user5", "$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2uheWG/igi.", 1 }
                });

            migrationBuilder.InsertData(
                table: "Masters",
                columns: new[] { "Id", "QualificationId", "UserId" },
                values: new object[,]
                {
                    { 1, 2, 3 },
                    { 2, 3, 4 },
                    { 3, 1, 5 }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CreatedAt", "MasterId", "Rating", "ServiceId", "UserId" },
                values: new object[,]
                {
                    { 1, "Отличная работа!", new DateTime(2024, 7, 21, 12, 0, 0, 0, DateTimeKind.Utc), null, 5, 1, 8 },
                    { 3, "Костюм получился шикарный", new DateTime(2024, 7, 16, 10, 0, 0, 0, DateTimeKind.Utc), null, 5, 3, 7 },
                    { 5, "Превосходный результат!", new DateTime(2024, 8, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, 5, 9, 10 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CreatedAt", "MasterId", "ScheduledAt", "ServiceId", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2024, 7, 10, 11, 0, 0, 0, DateTimeKind.Utc), 1, "active", 6 },
                    { 2, new DateTime(2024, 7, 2, 9, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2024, 7, 15, 14, 0, 0, 0, DateTimeKind.Utc), 3, "active", 7 },
                    { 3, new DateTime(2024, 7, 3, 11, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2024, 7, 20, 10, 0, 0, 0, DateTimeKind.Utc), 5, "completed", 8 },
                    { 4, new DateTime(2024, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2024, 7, 25, 15, 0, 0, 0, DateTimeKind.Utc), 7, "active", 9 },
                    { 5, new DateTime(2024, 7, 5, 10, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2024, 8, 1, 10, 0, 0, 0, DateTimeKind.Utc), 9, "active", 10 }
                });

            migrationBuilder.InsertData(
                table: "MasterServices",
                columns: new[] { "Id", "MasterId", "ServiceId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 7 },
                    { 4, 2, 3 },
                    { 5, 2, 4 },
                    { 6, 2, 9 },
                    { 7, 3, 5 },
                    { 8, 3, 6 },
                    { 9, 3, 10 },
                    { 10, 1, 8 }
                });

            migrationBuilder.InsertData(
                table: "QualificationRequests",
                columns: new[] { "Id", "CreatedAt", "MasterId", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 7, 1, 10, 0, 0, 0, DateTimeKind.Utc), 3, "pending" },
                    { 2, new DateTime(2024, 6, 1, 10, 0, 0, 0, DateTimeKind.Utc), 1, "approved" },
                    { 3, new DateTime(2024, 5, 1, 10, 0, 0, 0, DateTimeKind.Utc), 2, "rejected" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "CreatedAt", "MasterId", "Rating", "ServiceId", "UserId" },
                values: new object[,]
                {
                    { 2, "Мастер очень профессиональный", new DateTime(2024, 7, 11, 14, 0, 0, 0, DateTimeKind.Utc), 1, 4, null, 6 },
                    { 4, "Неплохо, но можно лучше", new DateTime(2024, 7, 26, 16, 0, 0, 0, DateTimeKind.Utc), 2, 3, null, 9 }
                });

            migrationBuilder.InsertData(
                table: "QueueEntries",
                columns: new[] { "Id", "BookingId", "QueueNumber" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 2 },
                    { 3, 3, 3 },
                    { 4, 4, 4 },
                    { 5, 5, 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_MasterId",
                table: "Bookings",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ServiceId",
                table: "Bookings",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_QualificationId",
                table: "Masters",
                column: "QualificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_UserId",
                table: "Masters",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MasterServices_MasterId_ServiceId",
                table: "MasterServices",
                columns: new[] { "MasterId", "ServiceId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MasterServices_ServiceId",
                table: "MasterServices",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_QualificationRequests_MasterId",
                table: "QualificationRequests",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_QueueEntries_BookingId",
                table: "QueueEntries",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_MasterId",
                table: "Reviews",
                column: "MasterId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_ServiceId",
                table: "Reviews",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_CategoryId",
                table: "Services",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_CollectionId",
                table: "Services",
                column: "CollectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterServices");

            migrationBuilder.DropTable(
                name: "QualificationRequests");

            migrationBuilder.DropTable(
                name: "QueueEntries");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Masters");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Qualifications");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Collections");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
