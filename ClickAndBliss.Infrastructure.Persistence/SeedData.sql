-- Скрипт для заполнения базы данных тестовыми данными
-- Click&Bliss - Интернет-магазин

-- Очистка существующих данных (если есть)
DELETE FROM [ProductReviews];
DELETE FROM [ShoppingCartItems];
DELETE FROM [OrderItems];
DELETE FROM [Orders];
DELETE FROM [Products];
DELETE FROM [Users];

-- Сброс автоинкремента
DBCC CHECKIDENT ('[Products]', RESEED, 0);
DBCC CHECKIDENT ('[Users]', RESEED, 0);
DBCC CHECKIDENT ('[Orders]', RESEED, 0);
DBCC CHECKIDENT ('[OrderItems]', RESEED, 0);
DBCC CHECKIDENT ('[ProductReviews]', RESEED, 0);
DBCC CHECKIDENT ('[ShoppingCartItems]', RESEED, 0);

-- Добавление тестовых пользователей
INSERT INTO [Users] ([FirstName], [LastName], [Email], [Phone], [PasswordHash], [CreatedAt], [IsActive]) VALUES
(N'Иван', N'Иванов', 'ivan@example.com', '+7(999)123-45-67', 'AQAAAAIAAYagAAAAELbXpFJgS2BqONy+0BcI3xI8Q8kQvM2Np4RqX7Yt1U=', GETUTCDATE(), 1),
(N'Мария', N'Петрова', 'maria@example.com', '+7(999)234-56-78', 'AQAAAAIAAYagAAAAELbXpFJgS2BqONy+0BcI3xI8Q8kQvM2Np4RqX7Yt1U=', GETUTCDATE(), 1),
(N'Алексей', N'Сидоров', 'alex@example.com', '+7(999)345-67-89', 'AQAAAAIAAYagAAAAELbXpFJgS2BqONy+0BcI3xI8Q8kQvM2Np4RqX7Yt1U=', GETUTCDATE(), 1),
(N'Елена', N'Козлова', 'elena@example.com', '+7(999)456-78-90', 'AQAAAAIAAYagAAAAELbXpFJgS2BqONy+0BcI3xI8Q8kQvM2Np4RqX7Yt1U=', GETUTCDATE(), 1),
(N'Дмитрий', N'Новиков', 'dmitry@example.com', '+7(999)567-89-01', 'AQAAAAIAAYagAAAAELbXpFJgS2BqONy+0BcI3xI8Q8kQvM2Np4RqX7Yt1U=', GETUTCDATE(), 1);

-- Добавление тестовых продуктов
INSERT INTO [Products] ([Name], [Description], [Price], [ImageUrl], [StockQuantity], [Category], [Brand], [AverageRating], [ReviewCount], [IsActive], [CreatedAt]) VALUES
-- Электроника
(N'iPhone 15 Pro', N'Новейший смартфон Apple с титановым корпусом, процессором A17 Pro и профессиональной камерой', 129999.00, 'https://images.unsplash.com/photo-1592750475338-74b7b21085ab?w=500&h=500&fit=crop', 25, N'Смартфоны', N'Apple', 4.8, 156, 1, GETUTCDATE()),

(N'MacBook Air M2', N'Ультратонкий ноутбук с чипом M2, 13.6-дюймовым дисплеем Liquid Retina и до 18 часов автономной работы', 149999.00, 'https://images.unsplash.com/photo-1541807084-5c03b5e906e0?w=500&h=500&fit=crop', 15, N'Ноутбуки', N'Apple', 4.9, 89, 1, GETUTCDATE()),

(N'Samsung Galaxy S24', N'Флагманский Android-смартфон с искусственным интеллектом, 200-мегапиксельной камерой и стилусом S Pen', 89999.00, 'https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=500&h=500&fit=crop', 30, N'Смартфоны', N'Samsung', 4.7, 203, 1, GETUTCDATE()),

(N'Sony WH-1000XM5', N'Беспроводные наушники с активным шумоподавлением, 30-часовой автономностью и превосходным звуком', 29999.00, 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=500&h=500&fit=crop', 40, N'Аудио', N'Sony', 4.6, 178, 1, GETUTCDATE()),

-- Одежда
(N'Джинсы Levi''s 501', N'Классические прямые джинсы из денима премиум-качества, универсальный фасон для любого случая', 8999.00, 'https://images.unsplash.com/photo-1542272604-787c3835535d?w=500&h=500&fit=crop', 50, N'Джинсы', N'Levi''s', 4.5, 342, 1, GETUTCDATE()),

(N'Футболка Nike Dri-FIT', N'Спортивная футболка с технологией отвода влаги, идеальна для тренировок и активного отдыха', 3999.00, 'https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=500&h=500&fit=crop', 75, N'Футболки', N'Nike', 4.4, 267, 1, GETUTCDATE()),

(N'Кроссовки Adidas Ultraboost', N'Беговые кроссовки с технологией Boost, обеспечивающей максимальную амортизацию и отдачу энергии', 15999.00, 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=500&h=500&fit=crop', 35, N'Кроссовки', N'Adidas', 4.8, 189, 1, GETUTCDATE()),

-- Книги
(N'Война и мир', N'Великий роман-эпопея Льва Толстого о русском обществе в эпоху наполеоновских войн', 1299.00, 'https://images.unsplash.com/photo-1544947950-fa07a98d237f?w=500&h=500&fit=crop', 100, N'Классическая литература', N'АСТ', 4.9, 456, 1, GETUTCDATE()),

(N'Мастер и Маргарита', N'Культовый роман Михаила Булгакова о добре и зле, любви и предательстве', 999.00, 'https://images.unsplash.com/photo-1543002588-bfa74002ed7e?w=500&h=500&fit=crop', 80, N'Современная литература', N'Азбука', 4.8, 389, 1, GETUTCDATE()),

-- Дом и сад
(N'Кофемашина DeLonghi', N'Автоматическая кофемашина для приготовления эспрессо, капучино и латте в домашних условиях', 89999.00, 'https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=500&h=500&fit=crop', 12, N'Бытовая техника', N'DeLonghi', 4.7, 134, 1, GETUTCDATE()),

(N'Набор ножей Wüsthof', N'Профессиональный набор кухонных ножей из высококачественной немецкой стали с деревянным блоком', 15999.00, 'https://images.unsplash.com/photo-1588668214407-6ea9a6d8c272?w=500&h=500&fit=crop', 25, N'Кухонная утварь', N'Wüsthof', 4.6, 98, 1, GETUTCDATE()),

(N'Растение Монстера', N'Крупное тропическое растение с эффектными резными листьями, идеально для украшения интерьера', 3999.00, 'https://images.unsplash.com/photo-1466781783364-36c955e42a7f?w=500&h=500&fit=crop', 30, N'Растения', N'GreenHouse', 4.5, 67, 1, GETUTCDATE()),

-- Спорт и отдых
(N'Велосипед Trek Domane', N'Шоссейный велосипед для выносливости с карбоновой рамой и электронной системой переключения передач', 299999.00, 'https://images.unsplash.com/photo-1532298229144-0ec0c57515c7?w=500&h=500&fit=crop', 8, N'Велосипеды', N'Trek', 4.9, 45, 1, GETUTCDATE()),

(N'Сноуборд Burton Custom', N'Универсальный сноуборд для всех стилей катания с деревянным сердечником и технологией Channel', 89999.00, 'https://images.unsplash.com/photo-1551524168-0f1740e6d2ca?w=500&h=500&fit=crop', 15, N'Сноуборды', N'Burton', 4.7, 78, 1, GETUTCDATE()),

(N'Тренажер Life Fitness', N'Многофункциональный кардиотренажер с ЖК-дисплеем, Bluetooth-подключением и 20 программами тренировок', 199999.00, 'https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=500&h=500&fit=crop', 5, N'Тренажеры', N'Life Fitness', 4.6, 56, 1, GETUTCDATE()),

-- Красота и здоровье
(N'Крем для лица La Mer', N'Люксовый увлажняющий крем с морскими минералами и экстрактами водорослей', 15999.00, 'https://images.unsplash.com/photo-1556228720-195a672e8a03?w=500&h=500&fit=crop', 20, N'Уход за лицом', N'La Mer', 4.8, 234, 1, GETUTCDATE()),

(N'Духи Chanel N°5', N'Легендарный аромат с нотами иланг-иланга, розы и жасмина в элегантном флаконе', 12999.00, 'https://images.unsplash.com/photo-1541643600914-78b084683601?w=500&h=500&fit=crop', 35, N'Парфюмерия', N'Chanel', 4.9, 189, 1, GETUTCDATE()),

(N'Маска для лица SK-II', N'Восстанавливающая тканевая маска с экстрактом пименто для мгновенного сияния кожи', 2999.00, 'https://images.unsplash.com/photo-1571781926291-c477ebfd024b?w=500&h=500&fit=crop', 60, N'Маски для лица', N'SK-II', 4.5, 156, 1, GETUTCDATE());

-- Добавление отзывов о продуктах
INSERT INTO [ProductReviews] ([ProductId], [UserId], [Rating], [Comment], [CreatedAt]) VALUES
-- Отзывы на iPhone 15 Pro
(1, 2, 5, N'Отличный телефон! Камера просто супер, батарея держит долго.', GETUTCDATE()),
(1, 3, 4, N'Хороший смартфон, но цена завышена. Качество на высоте.', GETUTCDATE()),
(1, 4, 5, N'Лучший iPhone из всех, что у меня были. Рекомендую!', GETUTCDATE()),

-- Отзывы на MacBook Air
(2, 1, 5, N'Невероятно быстрый и легкий ноутбук. Работаю целый день без подзарядки.', GETUTCDATE()),
(2, 5, 4, N'Отличный выбор для работы и учебы. Экран очень качественный.', GETUTCDATE()),

-- Отзывы на Samsung Galaxy
(3, 2, 4, N'Хороший Android-смартфон. Камера отличная, но батарея могла бы быть лучше.', GETUTCDATE()),
(3, 4, 5, N'Превзошел все мои ожидания! S Pen очень удобен для заметок.', GETUTCDATE()),

-- Отзывы на наушники Sony
(4, 1, 4, N'Отличное качество звука, но шумоподавление могло бы быть лучше.', GETUTCDATE()),
(4, 3, 5, N'Лучшие наушники, которые я когда-либо покупал. Звук потрясающий!', GETUTCDATE()),

-- Отзывы на джинсы
(5, 2, 5, N'Классические джинсы отличного качества. Сидят идеально!', GETUTCDATE()),
(5, 5, 4, N'Хорошие джинсы, но размер немного маловат.', GETUTCDATE()),

-- Отзывы на футболку Nike
(6, 1, 4, N'Удобная футболка для тренировок. Материал качественный.', GETUTCDATE()),
(6, 4, 5, N'Отлично отводит влагу, не прилипает к телу. Рекомендую!', GETUTCDATE()),

-- Отзывы на кроссовки Adidas
(7, 3, 5, N'Лучшие кроссовки для бега! Очень комфортные и легкие.', GETUTCDATE()),
(7, 5, 4, N'Хорошие кроссовки, но подошва быстро изнашивается.', GETUTCDATE()),

-- Отзывы на книги
(8, 1, 5, N'Великолепная классика! Читаю уже третий раз.', GETUTCDATE()),
(8, 2, 5, N'Обязательно к прочтению каждому образованному человеку.', GETUTCDATE()),

(9, 3, 4, N'Интересная книга, но местами сложно читается.', GETUTCDATE()),
(9, 4, 5, N'Гениальное произведение! Перечитываю каждый год.', GETUTCDATE()),

-- Отзывы на кофемашину
(10, 1, 5, N'Отличная кофемашина! Кофе получается как в кафе.', GETUTCDATE()),
(10, 5, 4, N'Хорошая машина, но требует регулярной очистки.', GETUTCDATE()),

-- Отзывы на ножи
(11, 2, 5, N'Профессиональные ножи отличного качества. Очень острые!', GETUTCDATE()),
(11, 4, 4, N'Хороший набор, но цена высоковата.', GETUTCDATE()),

-- Отзывы на растение
(12, 1, 4, N'Красивое растение, но требует много внимания.', GETUTCDATE()),
(12, 3, 5, N'Отлично украшает интерьер! Растет быстро.', GETUTCDATE()),

-- Отзывы на велосипед
(13, 2, 5, N'Потрясающий велосипед! Очень легкий и быстрый.', GETUTCDATE()),
(13, 5, 4, N'Отличный выбор для длительных поездок.', GETUTCDATE()),

-- Отзывы на сноуборд
(14, 1, 4, N'Хороший сноуборд для начинающих и продвинутых.', GETUTCDATE()),
(14, 4, 5, N'Отличное качество! Катаюсь уже третий сезон.', GETUTCDATE()),

-- Отзывы на тренажер
(15, 3, 4, N'Хороший тренажер, но занимает много места.', GETUTCDATE()),
(15, 5, 5, N'Отличное качество сборки! Программы тренировок разнообразные.', GETUTCDATE()),

-- Отзывы на косметику
(16, 2, 5, N'Люксовый крем! Кожа стала намного лучше.', GETUTCDATE()),
(16, 4, 4, N'Хороший крем, но очень дорогой.', GETUTCDATE()),

(17, 1, 5, N'Классический аромат! Носить его - это удовольствие.', GETUTCDATE()),
(17, 3, 5, N'Лучшие духи в моей коллекции!', GETUTCDATE()),

(18, 2, 4, N'Хорошая маска, эффект заметен сразу.', GETUTCDATE()),
(18, 5, 5, N'Отличная маска! Кожа сияет после использования.', GETUTCDATE());

-- Обновление средних рейтингов и количества отзывов
UPDATE p 
SET p.AverageRating = (
    SELECT CAST(AVG(CAST(pr.Rating AS FLOAT)) AS FLOAT)
    FROM ProductReviews pr 
    WHERE pr.ProductId = p.Id
),
p.ReviewCount = (
    SELECT COUNT(*)
    FROM ProductReviews pr 
    WHERE pr.ProductId = p.Id
)
FROM Products p;

PRINT N'База данных успешно заполнена тестовыми данными!';
PRINT N'Добавлено:';
PRINT N'- 5 пользователей';
PRINT N'- 18 продуктов';
PRINT N'- 35 отзывов';
