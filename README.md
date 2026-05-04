# 🎬 TopMovies — ASP.NET Core MVC

> Веб-додаток «10 найкращих фільмів» на базі **ASP.NET Core 8 MVC** з **Entity Framework Core** та **SQL Server LocalDB**.

---

## 📸 Скріншоти

| Головна сторінка | Картки фільмів |
|------------------|----------------|
| ![Hero section](screenshots/hero.png) | ![Movie grid](screenshots/grid.png) |

---

## 🗄️ Структура бази даних

**Таблиця `Movies`:**

| Колонка     | Тип            | Опис                          |
|-------------|----------------|-------------------------------|
| Id          | int (PK)       | Автоінкремент                 |
| Title       | nvarchar(200)  | Назва фільму                  |
| Director    | nvarchar(200)  | Режисер                       |
| Genre       | nvarchar(100)  | Жанр                          |
| Year        | int            | Рік випуску                   |
| PosterPath  | nvarchar(500)  | Шлях до постера               |
| Description | nvarchar(1000) | Короткий опис                 |
| Rank        | int            | Позиція у рейтингу (1–10)     |
| Rating      | float          | IMDb-рейтинг для відображення |

---

## 🏗️ Архітектура

```
TopMovies/
├── Controllers/
│   └── HomeController.cs          ← GET / → читає Movies з БД, повертає View
│
├── Data/
│   └── AppDbContext.cs            ← DbContext + HasData seed (10 фільмів)
│
├── Models/
│   └── Movie.cs                   ← Entity + DataAnnotations
│
├── Migrations/
│   ├── 20240101000000_InitialCreate.cs
│   └── AppDbContextModelSnapshot.cs
│
├── Views/
│   ├── Home/Index.cshtml          ← Головна сторінка (список фільмів)
│   └── Shared/_Layout.cshtml      ← Загальний шаблон
│
├── wwwroot/
│   ├── css/site.css               ← Cinematic dark theme
│   ├── js/site.js
│   └── images/posters/            ← Постери (jpg/png) + placeholder.svg
│
├── Program.cs                     ← Конфігурація DI, EF Core, MVC
└── appsettings.json               ← Connection string до SQL Server
```

---

## 🚀 Запуск

### Вимоги

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server або **SQL Server LocalDB** (входить до Visual Studio)

### Кроки

```bash
# 1. Клонувати репозиторій
git clone https://github.com/YOUR_NAME/TopMovies.git
cd TopMovies

# 2. Застосувати міграції та заповнити БД (автоматично при старті)
dotnet run
```

Відкрийте браузер: **https://localhost:7xxx** або **http://localhost:5xxx**

> ℹ️ Міграції застосовуються автоматично через `db.Database.Migrate()` в `Program.cs`.

### Зміна рядка підключення

Відредагуйте `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TopMoviesDb;Trusted_Connection=True;"
  }
}
```

---

## 🎨 UI

- **Тема:** Cinematic Dark — темний фон, золоті акценти, зернисте накладення
- **Шрифти:** Cormorant Garamond (display) + Syne (UI)
- **Анімації:** staggered card reveal, hover lift з gold glow
- **Адаптивність:** 3 колонки → 2 → 1 (mobile)

---

## 🛠️ Команди EF Core (довідка)

```bash
# Додати нову міграцію
dotnet ef migrations add MigrationName

# Застосувати міграції вручну
dotnet ef database update

# Скидання БД
dotnet ef database drop
```

---

## 📦 NuGet-пакети

| Пакет | Версія |
|-------|--------|
| Microsoft.EntityFrameworkCore | 8.0.0 |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.0 |
| Microsoft.EntityFrameworkCore.Tools | 8.0.0 |
| Microsoft.EntityFrameworkCore.Design | 8.0.0 |

---

## Ліцензія

MIT
