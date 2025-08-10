# 🛍️ Click&Bliss - E-commerce Platform

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-blue.svg)](https://dotnet.microsoft.com/download/dotnet/9.0)
[![Blazor Server](https://img.shields.io/badge/Blazor-Server-green.svg)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-9.0-orange.svg)](https://docs.microsoft.com/en-us/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-red.svg)](https://www.microsoft.com/en-us/sql-server)

**Click&Bliss** - это современная платформа электронной коммерции, построенная на основе .NET 9.0 и Blazor Server. Приложение предоставляет полнофункциональную систему управления интернет-магазином с поддержкой многоязычности и современной архитектурой.

## ✨ Основные возможности

- 🛒 **Управление товарами** - полный CRUD для каталога товаров
- 👥 **Система пользователей** - регистрация, авторизация и управление профилями
- 🛍️ **Корзина покупок** - добавление товаров, изменение количества
- 📦 **Управление заказами** - создание, отслеживание и обработка заказов
- ⭐ **Отзывы и рейтинги** - система оценки товаров пользователями
- 💰 **Мультивалютность** - поддержка различных валют
- 🔐 **Безопасность** - аутентификация на основе cookies и авторизация по ролям
- 📱 **Адаптивный дизайн** - оптимизация для всех устройств

## 🏗️ Архитектура

Проект построен с использованием **Clean Architecture** и **Domain-Driven Design (DDD)** принципов:

```
ClickAndBliss/
├── 📁 ClickAndBliss.Domain/          # Доменная модель и интерфейсы
├── 📁 ClickAndBliss.Application/      # Бизнес-логика и сервисы
├── 📁 ClickAndBliss.Infrastructure/   # Внешние зависимости
├── 📁 ClickAndBliss.Infrastructure.Persistence/  # Работа с базой данных
└── 📁 ClickAndBliss.Web/             # Blazor Server веб-приложение
```

### Технологический стек

- **Backend**: .NET 9.0, ASP.NET Core
- **Frontend**: Blazor Server, Razor Components
- **Database**: SQL Server с Entity Framework Core 9.0
- **Authentication**: Cookie-based authentication
- **Architecture**: Clean Architecture, Repository Pattern
- **Language**: C# 12.0

## 🚀 Быстрый старт

### Предварительные требования

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server) или [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) или [VS Code](https://code.visualstudio.com/)

### Установка и запуск

1. **Клонирование репозитория**
   ```bash
   git clone https://github.com/yourusername/ClickAndBliss.git
   cd ClickAndBliss
   ```

2. **Настройка базы данных**
   - Создайте базу данных в SQL Server
   - Обновите строку подключения в `appsettings.json`
   - Выполните миграции EF Core

3. **Запуск приложения**
   ```bash
   cd ClickAndBliss.Web
   dotnet run
   ```

4. **Откройте браузер**
   ```
   https://localhost:5001
   ```

## 📊 Структура базы данных

Основные сущности системы:

- **Users** - пользователи системы
- **Products** - товары каталога
- **Orders** - заказы клиентов
- **OrderItems** - позиции заказов
- **ShoppingCartItems** - элементы корзины
- **ProductReviews** - отзывы о товарах

## 🔧 Конфигурация

### Строка подключения к базе данных

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ClickAndBliss;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Настройки аутентификации

- **Login Path**: `/login`
- **Logout Path**: `/logout`
- **Cookie Expiration**: 30 дней
- **Admin Policy**: `AdminOnly`

## 🛠️ Разработка

### Добавление новых функций

1. Создайте сущность в `ClickAndBliss.Domain/Entities/`
2. Добавьте интерфейс репозитория в `ClickAndBliss.Domain/Interfaces/`
3. Реализуйте репозиторий в `ClickAndBliss.Infrastructure.Persistence/Repositories/`
4. Создайте сервис в `ClickAndBliss.Application/Services/`
5. Добавьте Blazor компонент в `ClickAndBliss.Web/Pages/`

### Миграции базы данных

```bash
# Создание миграции
dotnet ef migrations add MigrationName --project ClickAndBliss.Infrastructure.Persistence

# Применение миграций
dotnet ef database update --project ClickAndBliss.Infrastructure.Persistence
```

## 🧪 Тестирование

```bash
# Запуск всех тестов
dotnet test

# Запуск тестов с покрытием
dotnet test --collect:"XPlat Code Coverage"
```

## 📝 Лицензия

Этот проект распространяется под лицензией MIT. См. файл [LICENSE](LICENSE) для получения дополнительной информации.

## 🤝 Вклад в проект

Мы приветствуем вклад в развитие проекта! Пожалуйста, ознакомьтесь с нашим [Contributing Guide](CONTRIBUTING.md) для получения дополнительной информации.

### Как внести свой вклад

1. Fork репозитория
2. Создайте feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit изменения (`git commit -m 'Add some AmazingFeature'`)
4. Push в branch (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

## 📞 Поддержка

Если у вас есть вопросы или предложения:

- 📧 Email: support@clickandbliss.com
- 🐛 Issues: [GitHub Issues](https://github.com/yourusername/ClickAndBliss/issues)
- 💬 Discussions: [GitHub Discussions](https://github.com/yourusername/ClickAndBliss/discussions)

## 🙏 Благодарности

- [Microsoft](https://microsoft.com) за .NET и Blazor
- [Entity Framework Team](https://github.com/dotnet/efcore) за EF Core
- Сообщество .NET за вдохновение и поддержку

---

**⭐ Если проект вам понравился, поставьте звездочку!**

**🔄 Не забудьте подписаться на обновления!**
