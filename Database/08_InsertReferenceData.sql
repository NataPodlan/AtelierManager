INSERT INTO hr.position (position_name)
VALUES
    (N'Менеджер'),
    (N'Раскройщик'),
    (N'Швея');

INSERT INTO dbo.model_category (category_name)
VALUES
    (N'Платья'),
    (N'Юбки'),
    (N'Брюки'),
    (N'Блузки'),
    (N'Рубашки'),
    (N'Жакеты'),
    (N'Костюмы'),
    (N'Пальто'),
    (N'Куртки'),
    (N'Жилеты');

INSERT INTO dbo.application_status (status_name)
VALUES
    (N'Новая'),
    (N'Одобрена'),
    (N'Отклонена'),
    (N'Отменена');

INSERT INTO dbo.order_status (status_name)
VALUES
    (N'Ожидает предоплаты'),
    (N'В производстве'),
    (N'Готов'),
    (N'Выдан'),
    (N'Отменен');

INSERT INTO dbo.payment_status (status_name)
VALUES
    (N'Проведен'),
    (N'Отменен');

INSERT INTO dbo.cancellation_status (status_name)
VALUES
    (N'На рассмотрении'),
    (N'Одобрен'),
    (N'Отклонен');
