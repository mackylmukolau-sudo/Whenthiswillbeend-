using Microsoft.EntityFrameworkCore;
using TopMovies.Models;

namespace TopMovies.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                Id = 1, Rank = 1,
                Title = "Втеча з Шоушенка", Director = "Френк Дарабонт",
                Genre = "Драма", Year = 1994, Rating = 9.3,
                PosterPath = "/images/posters/shawshank.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=6hB3S9bIaco",
                Description = "Банкір Енді Дюфресн потрапляє до в'язниці за злочин, якого не чинив. "
                            + "Роками він зберігає надію і людяність, змінюючи тих, хто поруч."
            },
            new Movie
            {
                Id = 2, Rank = 2,
                Title = "Хрещений батько", Director = "Френсіс Форд Коппола",
                Genre = "Кримінальна драма", Year = 1972, Rating = 9.2,
                PosterPath = "/images/posters/godfather.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=sY1S34973zA",
                Description = "Сага про могутню мафіозну родину Корлеоне — боротьба за владу, честь "
                            + "і ціна, яку платить кожен, хто стає частиною Сім'ї."
            },
            new Movie
            {
                Id = 3, Rank = 3,
                Title = "Темний лицар", Director = "Крістофер Нолан",
                Genre = "Бойовик / Трилер", Year = 2008, Rating = 9.0,
                PosterPath = "/images/posters/dark_knight.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=EXeTwQWrcwY",
                Description = "Бетмен протистоїть Джокеру — агенту хаосу, чия єдина мета — довести, "
                            + "що будь-яка людина може стати злочинцем."
            },
            new Movie
            {
                Id = 4, Rank = 4,
                Title = "Список Шиндлера", Director = "Стівен Спілберг",
                Genre = "Історична драма", Year = 1993, Rating = 9.0,
                PosterPath = "/images/posters/schindlers_list.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=gG22XNhtnoY",
                Description = "Під час Голокосту бізнесмен Оскар Шиндлер рятує понад тисячу єврейських "
                            + "робітників від знищення у таборах смерті."
            },
            new Movie
            {
                Id = 5, Rank = 5,
                Title = "Форрест Гамп", Director = "Роберт Земекіс",
                Genre = "Драма / Комедія", Year = 1994, Rating = 8.8,
                PosterPath = "/images/posters/forrest_gump.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=bLvqoHBptjg",
                Description = "Простодушний Форрест Гамп крізь усе своє незвичайне життя несе одну просту "
                            + "істину: «Життя — як коробка шоколадних цукерок»."
            },
            new Movie
            {
                Id = 6, Rank = 6,
                Title = "Початок", Director = "Крістофер Нолан",
                Genre = "Наукова фантастика", Year = 2010, Rating = 8.8,
                PosterPath = "/images/posters/inception.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=YoHD9XEInc0",
                Description = "Злодій, здатний проникати у сни людей, отримує завдання не вкрасти ідею, "
                            + "а навпаки — імплантувати її у свідомість жертви."
            },
            new Movie
            {
                Id = 7, Rank = 7,
                Title = "Матриця", Director = "Лана та Лілі Вачовскі",
                Genre = "Наукова фантастика", Year = 1999, Rating = 8.7,
                PosterPath = "/images/posters/matrix.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=vKQi3bBA1y8",
                Description = "Хакер Нео з'ясовує, що реальний світ — лише комп'ютерна симуляція, "
                            + "та приєднується до повстання людей проти машин."
            },
            new Movie
            {
                Id = 8, Rank = 8,
                Title = "Інтерстеллар", Director = "Крістофер Нолан",
                Genre = "Наукова фантастика", Year = 2014, Rating = 8.7,
                PosterPath = "/images/posters/interstellar.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=zSWdZVtXT7E",
                Description = "Команда астронавтів вирушає крізь червоточину у пошуках нової планети "
                            + "для людства, а батько змагається з часом і любов'ю до доньки."
            },
            new Movie
            {
                Id = 9, Rank = 9,
                Title = "Леон", Director = "Люк Бессон",
                Genre = "Трилер / Драма", Year = 1994, Rating = 8.5,
                PosterPath = "/images/posters/leon.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=a1HKoRc_tDw",
                Description = "Одинокий кілер-професіонал Леон береться захистити дванадцятирічну Матильду, "
                            + "після того як її сім'ю вбиває продажний поліцейський."
            },
            new Movie
            {
                Id = 10, Rank = 10,
                Title = "Бійцівський клуб", Director = "Девід Фінчер",
                Genre = "Драма / Трилер", Year = 1999, Rating = 8.8,
                PosterPath = "/images/posters/fight_club.jpg",
                TrailerUrl = "https://www.youtube.com/watch?v=qtRKdVHc-cE",
                Description = "Невдоволений офісний працівник і харизматичний торговець милом засновують "
                            + "підпільний бійцівський клуб, що переростає у щось незбагненне."
            }
        );
    }
}
