using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace pr10.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Halls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    TotalSeats = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Halls", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<double>(type: "float", nullable: false),
                    AgeRating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Genres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PosterUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Login = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    HallId = table.Column<int>(type: "int", nullable: false),
                    DateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sessions_Halls_HallId",
                        column: x => x.HallId,
                        principalTable: "Halls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sessions_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<int>(type: "int", nullable: false),
                    SeatNumber = table.Column<int>(type: "int", nullable: false),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Sessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Sessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Tickets_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Halls",
                columns: new[] { "Id", "Number", "Rating", "TotalSeats" },
                values: new object[,]
                {
                    { 1, 1, 4.5, 100 },
                    { 2, 2, 4.7999999999999998, 150 },
                    { 3, 3, 4.2000000000000002, 80 }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "AgeRating", "Description", "Genres", "PosterUrl", "Rating", "ReleaseDate", "Title" },
                values: new object[,]
                {
                    { 1, "12+", "История молодого Кориолана Сноу, который становится наставником трибьюта из Дистрикта 12 на 10-х Голодных играх. Ему поручено mentoring Люси Грэй Бэйрд, певицы из Дистрикта 12, но вскоре их отношения перерастают в нечто большее, чем просто наставничество.", "Фантастика, Приключения, Драма", "pack://application:,,,/Images/hungergames.jpg", 7.0, new DateTime(2023, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Голодные игры: Баллада о змеях и певчих птицах" },
                    { 2, "12+", "В канун Нового года судьбы людей из разных уголков страны переплетаются, и каждый получает шанс на маленькое чудо. Герои помогают друг другу поверить в волшебство праздника и найти истинное счастье в простых вещах.", "Комедия, Семейный", "pack://application:,,,/Images/yolki10.jpg", 6.2999999999999998, new DateTime(2023, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ёлки 10" },
                    { 3, "16+", "Продолжение истории о дружбе и преодолении: герои сталкиваются с новыми вызовами и учатся видеть возможности там, где другие видят преграды. Вместе они открывают для себя мир заново и находят смысл жизни в помощи другим.", "Драма, Комедия", "pack://application:,,,/Images/one_plus_one.jpg", 7.7999999999999998, new DateTime(2024, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "1+1: Новые горизонты" },
                    { 4, "6+", "Алёша Попович, Добрыня Никитич и Илья Муромец снова в деле: каждый день — новое приключение и испытание на прочность дружбы. Богатырям предстоит спасти царство от новых злодеев и доказать, что настоящая дружба сильнее любых преград.", "Мультфильм, Приключения, Семейный", "pack://application:,,,/Images/bogatyri_daily.jpg", 7.0999999999999996, new DateTime(2024, 6, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Три богатыря. Ни дня без подвига" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FullName", "Login", "Password" },
                values: new object[,]
                {
                    { 1, "admin@cinema.ru", "Администратор Системы", "admin", "admin123" },
                    { 2, "user@cinema.ru", "Иванов Иван Иванович", "user", "user123" }
                });

            migrationBuilder.InsertData(
                table: "Sessions",
                columns: new[] { "Id", "DateTime", "HallId", "MovieId", "Price" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 450m },
                    { 2, new DateTime(2026, 12, 14, 21, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 500m },
                    { 3, new DateTime(2026, 12, 15, 17, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 400m },
                    { 4, new DateTime(2026, 12, 15, 20, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 450m },
                    { 5, new DateTime(2026, 12, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 500m },
                    { 6, new DateTime(2026, 12, 14, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 500m },
                    { 7, new DateTime(2026, 12, 16, 21, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 550m },
                    { 8, new DateTime(2026, 12, 15, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 350m },
                    { 9, new DateTime(2026, 12, 16, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 400m },
                    { 10, new DateTime(2026, 12, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 450m },
                    { 11, new DateTime(2026, 12, 15, 21, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 500m },
                    { 12, new DateTime(2026, 12, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 450m },
                    { 13, new DateTime(2026, 12, 16, 21, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 500m },
                    { 14, new DateTime(2026, 12, 17, 19, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 500m },
                    { 15, new DateTime(2026, 12, 18, 20, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 550m },
                    { 16, new DateTime(2026, 12, 17, 17, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 400m },
                    { 17, new DateTime(2026, 12, 17, 20, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 450m },
                    { 18, new DateTime(2026, 12, 18, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 500m },
                    { 19, new DateTime(2026, 12, 19, 17, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 450m },
                    { 20, new DateTime(2026, 12, 19, 20, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 500m },
                    { 21, new DateTime(2026, 12, 17, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 500m },
                    { 22, new DateTime(2026, 12, 18, 21, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 550m },
                    { 23, new DateTime(2026, 12, 19, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, 500m },
                    { 24, new DateTime(2026, 12, 17, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 350m },
                    { 25, new DateTime(2026, 12, 17, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 400m },
                    { 26, new DateTime(2026, 12, 18, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 350m },
                    { 27, new DateTime(2026, 12, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 400m },
                    { 28, new DateTime(2026, 12, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 400m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_HallId",
                table: "Sessions",
                column: "HallId");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_MovieId",
                table: "Sessions",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_SessionId",
                table: "Tickets",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_UserId",
                table: "Tickets",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Halls");

            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
