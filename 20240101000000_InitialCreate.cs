using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TopMovies.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id          = table.Column<int>(nullable: false)
                                       .Annotation("SqlServer:Identity", "1, 1"),
                    Title       = table.Column<string>(maxLength: 200, nullable: false),
                    Director    = table.Column<string>(maxLength: 200, nullable: false),
                    Genre       = table.Column<string>(maxLength: 100, nullable: false),
                    Year        = table.Column<int>(nullable: false),
                    PosterPath  = table.Column<string>(maxLength: 500, nullable: true),
                    Description = table.Column<string>(maxLength: 1000, nullable: false),
                    Rank        = table.Column<int>(nullable: false),
                    Rating      = table.Column<double>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            // ── Seed data ──────────────────────────────────────────────────
            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id","Title","Director","Genre","Year","Rating","Rank","PosterPath","Description" },
                values: new object[,]
                {
                    { 1,  "Втеча з Шоушенка",   "Френк Дарабонт",              "Драма",                  1994, 9.3, 1,  "/images/posters/shawshank.jpg",      "Банкір Енді Дюфресн потрапляє до в'язниці за злочин, якого не чинив. Роками він зберігає надію і людяність, змінюючи тих, хто поруч." },
                    { 2,  "Хрещений батько",     "Френсіс Форд Коппола",        "Кримінальна драма",       1972, 9.2, 2,  "/images/posters/godfather.jpg",       "Сага про могутню мафіозну родину Корлеоне — боротьба за владу, честь і ціна, яку платить кожен, хто стає частиною Сім'ї." },
                    { 3,  "Темний лицар",        "Крістофер Нолан",             "Бойовик / Трилер",        2008, 9.0, 3,  "/images/posters/dark_knight.jpg",     "Бетмен протистоїть Джокеру — агенту хаосу, чия єдина мета — довести, що будь-яка людина може стати злочинцем." },
                    { 4,  "Список Шиндлера",     "Стівен Спілберг",             "Історична драма",         1993, 9.0, 4,  "/images/posters/schindlers_list.jpg", "Під час Голокосту бізнесмен Оскар Шиндлер рятує понад тисячу єврейських робітників від знищення у таборах смерті." },
                    { 5,  "Форрест Гамп",        "Роберт Земекіс",              "Драма / Комедія",         1994, 8.8, 5,  "/images/posters/forrest_gump.jpg",    "Простодушний Форрест Гамп крізь усе своє незвичайне життя несе одну просту істину: «Життя — як коробка шоколадних цукерок»." },
                    { 6,  "Початок",             "Крістофер Нолан",             "Наукова фантастика",      2010, 8.8, 6,  "/images/posters/inception.jpg",       "Злодій, здатний проникати у сни людей, отримує завдання не вкрасти ідею, а навпаки — імплантувати її у свідомість жертви." },
                    { 7,  "Матриця",             "Лана та Лілі Вачовскі",       "Наукова фантастика",      1999, 8.7, 7,  "/images/posters/matrix.jpg",          "Хакер Нео з'ясовує, що реальний світ — лише комп'ютерна симуляція, та приєднується до повстання людей проти машин." },
                    { 8,  "Інтерстеллар",        "Крістофер Нолан",             "Наукова фантастика",      2014, 8.7, 8,  "/images/posters/interstellar.jpg",    "Команда астронавтів вирушає крізь червоточину у пошуках нової планети для людства, а батько змагається з часом і любов'ю до доньки." },
                    { 9,  "Леон",                "Люк Бессон",                  "Трилер / Драма",          1994, 8.5, 9,  "/images/posters/leon.jpg",            "Одинокий кілер-професіонал Леон береться захистити дванадцятирічну Матильду, після того як її сім'ю вбиває продажний поліцейський." },
                    { 10, "Бійцівський клуб",    "Девід Фінчер",                "Драма / Трилер",          1999, 8.8, 10, "/images/posters/fight_club.jpg",      "Невдоволений офісний працівник і харизматичний торговець милом засновують підпільний бійцівський клуб, що переростає у щось незбагненне." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Movies");
        }
    }
}
