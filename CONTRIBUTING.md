# 🤝 Руководство по вкладу в проект

Спасибо, что вы заинтересованы в развитии проекта **Click&Bliss**! Мы приветствуем любой вклад, который поможет сделать проект лучше.

## 📋 Содержание

- [Как внести свой вклад](#как-внести-свой-вклад)
- [Стиль кода](#стиль-кода)
- [Сообщения коммитов](#сообщения-коммитов)
- [Pull Request процесс](#pull-request-процесс)
- [Отчеты об ошибках](#отчеты-об-ошибках)
- [Предложения новых функций](#предложения-новых-функций)

## 🚀 Как внести свой вклад

### 1. Fork и клонирование

1. Сделайте fork репозитория на GitHub
2. Клонируйте ваш fork локально:
   ```bash
   git clone https://github.com/YOUR_USERNAME/ClickAndBliss.git
   cd ClickAndBliss
   ```

### 2. Создание ветки

Создайте новую ветку для ваших изменений:
```bash
git checkout -b feature/your-feature-name
# или для исправления ошибок:
git checkout -b fix/issue-description
```

### 3. Внесение изменений

- Внесите необходимые изменения в код
- Следуйте [стилю кода](#стиль-кода)
- Добавьте тесты для новых функций
- Обновите документацию при необходимости

### 4. Коммит изменений

```bash
git add .
git commit -m "feat: add new product search functionality"
```

### 5. Push и Pull Request

```bash
git push origin feature/your-feature-name
```

Затем создайте Pull Request на GitHub.

## 📝 Стиль кода

### C# код

- Используйте **C# 12.0** возможности
- Следуйте [Microsoft C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Используйте **nullable reference types** где это возможно
- Применяйте **async/await** для асинхронных операций

### Именование

- **Классы**: `PascalCase` (например, `ProductService`)
- **Методы**: `PascalCase` (например, `GetProductById`)
- **Переменные**: `camelCase` (например, `productId`)
- **Константы**: `UPPER_CASE` (например, `MAX_PRODUCT_COUNT`)

### Структура файлов

```
ClickAndBliss.Domain/
├── Entities/           # Доменные сущности
├── Interfaces/         # Интерфейсы репозиториев и сервисов
└── Enums/             # Перечисления

ClickAndBliss.Application/
├── Services/          # Бизнес-логика
├── DTOs/              # Data Transfer Objects
└── Interfaces/        # Интерфейсы сервисов

ClickAndBliss.Infrastructure.Persistence/
├── Repositories/      # Реализации репозиториев
├── Configurations/    # Конфигурации Entity Framework
└── Migrations/        # Миграции базы данных
```

## 💬 Сообщения коммитов

Используйте [Conventional Commits](https://www.conventionalcommits.org/) формат:

```
<type>[optional scope]: <description>

[optional body]

[optional footer(s)]
```

### Типы коммитов

- **feat**: новая функция
- **fix**: исправление ошибки
- **docs**: изменения в документации
- **style**: форматирование, отсутствующие точки с запятой и т.д.
- **refactor**: рефакторинг кода
- **test**: добавление или исправление тестов
- **chore**: обновление зависимостей, настройка сборки и т.д.

### Примеры

```bash
feat: add product search functionality
fix(auth): resolve login validation issue
docs: update API documentation
refactor(services): simplify product service logic
test: add unit tests for order repository
```

## 🔄 Pull Request процесс

### 1. Создание PR

- Убедитесь, что ваша ветка актуальна с `main`
- Опишите изменения в описании PR
- Укажите связанные issues
- Добавьте скриншоты для UI изменений

### 2. Описание PR

```markdown
## Описание
Краткое описание изменений

## Тип изменений
- [ ] Bug fix
- [ ] New feature
- [ ] Breaking change
- [ ] Documentation update

## Связанные issues
Closes #123

## Тестирование
- [ ] Unit tests passed
- [ ] Integration tests passed
- [ ] Manual testing completed

## Скриншоты (если применимо)
```

### 3. Code Review

- Все PR должны пройти code review
- Исправьте замечания ревьюера
- Убедитесь, что все проверки CI/CD прошли

## 🐛 Отчеты об ошибках

### Создание issue

1. Используйте [GitHub Issues](https://github.com/yourusername/ClickAndBliss/issues)
2. Выберите соответствующий шаблон
3. Опишите проблему подробно

### Шаблон для багов

```markdown
## Описание бага
Краткое описание проблемы

## Шаги для воспроизведения
1. Перейдите к '...'
2. Нажмите на '....'
3. Прокрутите вниз до '....'
4. Смотрите ошибку

## Ожидаемое поведение
Что должно происходить

## Фактическое поведение
Что происходит на самом деле

## Скриншоты
Если применимо, добавьте скриншоты

## Окружение
- OS: [например, Windows 10]
- Browser: [например, Chrome 120]
- .NET Version: [например, .NET 9.0]

## Дополнительная информация
Любая дополнительная информация
```

## 💡 Предложения новых функций

### Создание feature request

1. Используйте шаблон "Feature Request"
2. Опишите проблему, которую решает функция
3. Предложите возможные решения
4. Обсудите альтернативы

### Шаблон для feature request

```markdown
## Проблема
Описание проблемы, которую решает эта функция

## Предлагаемое решение
Описание предлагаемого решения

## Альтернативы
Рассмотренные альтернативы

## Дополнительная информация
Любая дополнительная информация
```

## 🧪 Тестирование

### Запуск тестов

```bash
# Все тесты
dotnet test

# Конкретный проект
dotnet test ClickAndBliss.Application.Tests

# С покрытием кода
dotnet test --collect:"XPlat Code Coverage"
```

### Написание тестов

- Покрывайте новую функциональность тестами
- Используйте [xUnit](https://xunit.net/) для unit тестов
- Используйте [Moq](https://github.com/moq/moq4) для мокирования
- Следуйте принципу AAA (Arrange, Act, Assert)

## 📚 Документация

### Обновление документации

- Обновляйте README.md при добавлении новых функций
- Добавляйте комментарии к публичным API
- Обновляйте примеры кода
- Создавайте новые markdown файлы для сложных функций

## 🔒 Безопасность

### Отчеты о уязвимостях

Если вы обнаружили уязвимость безопасности:

1. **НЕ** создавайте публичный issue
2. Отправьте email на security@clickandbliss.com
3. Опишите уязвимость подробно
4. Мы ответим в течение 48 часов

## 🎯 Приоритеты развития

### Высокий приоритет

- Исправления критических багов
- Улучшения безопасности
- Критические улучшения производительности

### Средний приоритет

- Новые функции
- Улучшения UX/UI
- Оптимизация кода

### Низкий приоритет

- Косметические изменения
- Дополнительная документация
- Улучшения разработки

## 📞 Получение помощи

### Каналы связи

- **GitHub Issues**: для багов и feature requests
- **GitHub Discussions**: для общих вопросов
- **Email**: support@clickandbliss.com

### Полезные ресурсы

- [.NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Blazor Documentation](https://docs.microsoft.com/en-us/aspnet/core/blazor/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

## 🙏 Благодарности

Спасибо всем участникам, которые вносят свой вклад в развитие проекта! Ваша помощь делает Click&Bliss лучше с каждым днем.

---

**Вместе мы создаем отличную платформу электронной коммерции! 🚀**
