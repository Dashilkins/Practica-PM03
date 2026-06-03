INSERT INTO [dbo].[Privileges] ([Id], [Name], [DiscountPercent], [Description]) VALUES
(1, N'Без льгот', 0, N'Стандартный тариф'),
(2, N'Ветеран труда', 50, N'Скидка 50%'),
(3, N'Инвалид 1 группы', 50, N'Скидка 50%'),
(4, N'Многодетная семья', 30, N'Скидка 30%');

INSERT INTO [dbo].[Persons] ([Id], [FullName], [PassportData], [PhoneNumber], [PrivilegeId]) VALUES
(1, N'Иванов Иван Иванович', N'4500 123456', N'+79161112233', 2),
(2, N'Петрова Мария Сергеевна', N'4501 654321', N'+79162223344', 1),
(3, N'Сидоров Алексей Петрович', N'4502 789012', N'+79163334455', 3),
(4, N'Козлова Елена Дмитриевна', N'4503 345678', N'+79164445566', 4);

INSERT INTO [dbo].[Apartments] ([Id], [Address], [TotalArea], [HeatedArea], [ResidentsCount], [OwnerId]) VALUES
(1, N'ул. Ленина, д. 15, кв. 42', 54.5, 48.0, 2, 1),
(2, N'ул. Ленина, д. 15, кв. 43', 62.0, 55.0, 3, 2),
(3, N'ул. Ленина, д. 17, кв. 101', 38.0, 32.0, 1, 3),
(4, N'ул. Ленина, д. 17, кв. 102', 78.5, 70.0, 5, 4);

INSERT INTO [dbo].[Services] ([Id], [Name], [Unit], [CurrentTariff], [CalculationType]) VALUES
(1, N'Отопление', N'Гкал/кв.м', 45.50, 'per_area'),
(2, N'Холодное водоснабжение', N'куб.м/чел', 38.20, 'per_person'),
(3, N'Горячее водоснабжение', N'куб.м/чел', 150.00, 'per_person'),
(4, N'Капитальный ремонт', N'кв.м', 12.00, 'per_area'),
(5, N'Вывоз ТКО', N'чел', 105.50, 'per_person');

INSERT INTO [dbo].[Residences] ([Id], [PersonId], [ApartmentId], [IsOwner]) VALUES
(1, 1, 1, 1),
(2, 2, 2, 1),
(3, 3, 3, 1),
(4, 4, 4, 1);