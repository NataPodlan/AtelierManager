USE Atelier_Demo_DB;
GO

SET XACT_ABORT ON;

DECLARE @clients int = 100;
DECLARE @models int = 50;
DECLARE @applications int = 150;
DECLARE @orders int = 100;

DECLARE @today date = CAST(GETDATE() AS date);

IF @clients < 3 OR @models < 1 OR @orders < 1
   OR @applications < @orders
    THROW 51001, N'Некорректное количество записей.', 1;

IF EXISTS (SELECT 1 FROM sales.client)
   OR EXISTS (SELECT 1 FROM sales.customer_order)
   OR EXISTS (SELECT 1 FROM sales.application)
   OR EXISTS (SELECT 1 FROM sales.model)
   OR EXISTS (SELECT 1 FROM hr.employee)
    THROW 51002, N'Рабочие таблицы уже заполнены.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Формирование последовательности чисел

    DECLARE @max int;

    SELECT @max = MAX(value)
    FROM (VALUES (@clients), (@models),
                 (@applications), (@orders)) v(value);

    ;WITH numbers AS (
        SELECT 1 AS n
        UNION ALL
        SELECT n + 1
        FROM numbers
        WHERE n < @max
    )
    SELECT n INTO #numbers
    FROM numbers
    OPTION (MAXRECURSION 0);


    -- Сотрудники

    SET IDENTITY_INSERT hr.employee ON;

    INSERT INTO hr.employee (employee_id, full_name, position_id)
    VALUES
        (1, N'Иванова Анна Сергеевна', 1),
        (2, N'Петрова Мария Олеговна', 1),
        (3, N'Соколова Елена Викторовна', 2),
        (4, N'Кузнецова Ольга Андреевна', 2),
        (5, N'Васильева Наталья Игоревна', 3),
        (6, N'Морозова Татьяна Алексеевна', 3),
        (7, N'Орлова Ирина Павловна', 2),
        (8, N'Федорова Екатерина Дмитриевна', 3);

    SET IDENTITY_INSERT hr.employee OFF;


    -- Клиенты

    SET IDENTITY_INSERT sales.client ON;

    INSERT INTO sales.client (
        client_id, full_name, birth_date, phone, email,
        address, registration_date, individual_measurements, status
    )
    SELECT n,
           CONCAT(
               CHOOSE(1 + n % 6, N'Иванова', N'Петрова',
                      N'Орлова', N'Соколова', N'Волкова', N'Попова'),
               N' ',
               CHOOSE(1 + (n / 6) % 6, N'Анна', N'Мария',
                      N'Елена', N'Ольга', N'Ирина', N'Наталья'),
               N' ',
               CHOOSE(1 + (n / 36) % 4, N'Сергеевна',
                      N'Андреевна', N'Игоревна', N'Олеговна')
           ),
           DATEFROMPARTS(1970 + n % 35, 1 + n % 12, 1 + n % 27),
           CONCAT('+7000', RIGHT(CONCAT('0000000', n), 7)),
           CONCAT('client', n, '@example.invalid'),
           CONCAT(N'Учебный адрес, дом ', n),
           DATEADD(day, -300, @today),
           CONCAT(N'ОГ ', 80 + n % 20,
                  N'; ОТ ', 60 + n % 20,
                  N'; ОБ ', 90 + n % 20),
           CASE
               WHEN n > @clients - 2 THEN N'Черный список'
               WHEN n % 10 = 0 THEN N'VIP'
               WHEN n % 4 = 0 THEN N'Новый'
               ELSE N'Обычный'
           END
    FROM #numbers
    WHERE n <= @clients;

    SET IDENTITY_INSERT sales.client OFF;


    -- Модели одежды

    SET IDENTITY_INSERT sales.model ON;

    INSERT INTO sales.model (
        model_id, model_name, description,
        recommended_materials, base_price, category_id
    )
    SELECT n,
           CONCAT(c.category_name, N' — ',
                  CHOOSE(1 + (n / 10) % 5,
                      N'Классика', N'Элегант', N'Лето',
                      N'Комфорт', N'Премиум'), N' ', n),
           N'Модель с индивидуальной посадкой',
           CHOOSE(1 + n % 5, N'Хлопок', N'Лен',
                  N'Шерсть', N'Вискоза', N'Шелк'),
           3000 + n * 150,
           c.category_id
    FROM #numbers
    JOIN dbo.model_category c ON c.category_id = 1 + (n - 1) % 10
    WHERE n <= @models;

    SET IDENTITY_INSERT sales.model OFF;


    -- Подготовка различных вариантов состояния заказов

    SELECT n AS order_id,
           1 + (n - 1) % 10 AS scenario,
           DATEADD(day,
               -CASE
                   WHEN (n - 1) % 10 IN (0, 1, 9) THEN 3 + n % 14
                   WHEN (n - 1) % 10 IN (2, 3) THEN 12 + n % 25
                   ELSE 20 + n % 130
               END, @today) AS order_date,
           CAST(3000 + n % 20 * 500 AS decimal(10,2)) AS total_cost,
           1 + n % 2 AS employee_id
    INTO #order_plan
    FROM #numbers
    WHERE n <= @orders;


    -- Заявки

    SET IDENTITY_INSERT sales.application ON;

    INSERT INTO sales.application (
        application_id, application_date, requirements,
        preferred_material, preferred_color,
        desired_deadline, client_id, model_id
    )
    SELECT n,
           COALESCE(DATEADD(day, -1, p.order_date),
                    DATEADD(day, -2 - n % 30, @today)),
           CONCAT(N'Индивидуальный пошив изделия ', n),
           CHOOSE(1 + n % 4, N'Хлопок', N'Лен', N'Шерсть', N'Шелк'),
           CHOOSE(1 + n % 4, N'Черный', N'Белый', N'Синий', N'Бежевый'),
           DATEADD(day, 25, COALESCE(p.order_date, @today)),
           CASE
               WHEN n <= @orders THEN 1 + (n - 1) % (@clients - 2)
               ELSE 1 + (n - 1) % @clients
           END,
           CASE
               WHEN n % 7 = 0 THEN NULL
               WHEN n % 3 = 0 THEN 1 + n % 5 % @models
               ELSE 1 + (n - 1) % @models
           END
    FROM #numbers
    LEFT JOIN #order_plan p ON p.order_id = n
    WHERE n <= @applications;

    SET IDENTITY_INSERT sales.application OFF;


    -- Начальные состояния заявок

    INSERT INTO sales.application_status_history
        (application_id, status_id, change_date)
    SELECT application_id, 1, application_date
    FROM sales.application;


    -- Одобрение заявок, по которым оформляются заказы

    INSERT INTO sales.application_status_history
        (application_id, status_id, employee_id, change_date)
    SELECT order_id, 2, employee_id, order_date
    FROM #order_plan;


    -- Отклоненные и отмененные заявки

    INSERT INTO sales.application_status_history
        (application_id, status_id, employee_id, change_date)
    SELECT application_id,
           CASE WHEN application_id % 4 = 0 THEN 3 ELSE 4 END,
           CASE WHEN application_id % 4 = 0 THEN 1 ELSE NULL END,
           DATEADD(day, 1, application_date)
    FROM sales.application
    WHERE application_id > @orders
      AND application_id % 4 IN (0, 1);


    -- Заказы (начальный статус установит триггер)

    SET IDENTITY_INSERT sales.customer_order ON;

    INSERT INTO sales.customer_order (
        order_id, application_id, order_date,
        characteristics, material, color,
        individual_measurements, total_cost, planned_ready_date
    )
    SELECT p.order_id, a.application_id, p.order_date,
           a.requirements, a.preferred_material, a.preferred_color,
           c.individual_measurements, p.total_cost,
           DATEADD(day, 20, p.order_date)
    FROM #order_plan p
    JOIN sales.application a ON a.application_id = p.order_id
    JOIN sales.client c ON c.client_id = a.client_id;

    SET IDENTITY_INSERT sales.customer_order OFF;


    -- Предоплата

    INSERT INTO sales.payment (
        order_id, payment_date, amount, payment_method, payment_type
    )
    SELECT order_id, DATEADD(day, 1, order_date),
           total_cost * 0.4,
           CASE WHEN order_id % 2 = 0
                THEN N'Наличный' ELSE N'Безналичный' END,
           N'Предоплата'
    FROM #order_plan
    WHERE scenario <> 1 OR order_id % 3 = 0;


    -- Окончательный расчет

    INSERT INTO sales.payment (
        order_id, payment_date, amount, payment_method, payment_type
    )
    SELECT order_id, DATEADD(day, 9, order_date),
           total_cost * 0.6,
           N'Безналичный', N'Окончательный расчет'
    FROM #order_plan
    WHERE scenario IN (6, 7, 8);


    -- Производственные задания

    INSERT INTO production.production_task (
        order_id, creation_date,
        transfer_to_production_date, instructions
    )
    SELECT order_id, DATEADD(day, 2, order_date),
           DATEADD(day, 2, order_date),
           N'Изготовить изделие по согласованным меркам'
    FROM #order_plan
    WHERE scenario IN (3, 4, 5, 6, 7, 8);


    -- Передача заказов в производство

    INSERT INTO sales.order_status_history
        (order_id, status_id, employee_id, change_date)
    SELECT order_id, 2, employee_id, DATEADD(day, 2, order_date)
    FROM #order_plan
    WHERE scenario IN (3, 4, 5, 6, 7, 8);


    -- Назначения на раскрой

    INSERT INTO production.stage_assignment
        (stage_name, task_id, employee_id, start_date, end_date)
    SELECT N'Раскрой', t.task_id, 3 + p.order_id % 2,
           CASE WHEN p.scenario >= 4
                THEN DATEADD(day, 3, p.order_date) END,
           CASE WHEN p.scenario >= 4
                THEN DATEADD(day, 4, p.order_date) END
    FROM production.production_task t
    JOIN #order_plan p ON p.order_id = t.order_id;


    -- Назначения на пошив

    INSERT INTO production.stage_assignment
        (stage_name, task_id, employee_id, start_date, end_date)
    SELECT N'Пошив', t.task_id, 5 + p.order_id % 2,
           CASE WHEN p.scenario >= 5
                THEN DATEADD(day, 5, p.order_date) END,
           CASE WHEN p.scenario >= 5
                THEN DATEADD(day, 8, p.order_date) END
    FROM production.production_task t
    JOIN #order_plan p ON p.order_id = t.order_id;


    -- Готовые заказы

    INSERT INTO sales.order_status_history
        (order_id, status_id, employee_id, change_date)
    SELECT order_id, 3, employee_id, DATEADD(day, 8, order_date)
    FROM #order_plan
    WHERE scenario IN (5, 6, 7, 8);


    -- Выданные заказы

    INSERT INTO sales.order_status_history
        (order_id, status_id, employee_id, change_date)
    SELECT order_id, 4, employee_id, DATEADD(day, 12, order_date)
    FROM #order_plan
    WHERE scenario IN (7, 8);


    -- Запросы на отмену

    INSERT INTO sales.cancellation_request (
        order_id, request_date, reason, approved_refund_amount
    )
    SELECT order_id,
           DATEADD(day, CASE WHEN scenario = 9 THEN 5 ELSE 2 END,
                   order_date),
           N'Изменение планов клиента',
           CASE WHEN scenario = 9 THEN
               CASE
                   WHEN order_id % 3 = 0 THEN 0
                   WHEN order_id % 3 = 1 THEN total_cost * 0.4
                   ELSE total_cost * 0.2
               END
           END
    FROM #order_plan
    WHERE scenario IN (9, 10)
       OR (scenario = 2 AND order_id % 3 = 0);


    -- Начальные состояния запросов на отмену

    INSERT INTO sales.cancellation_status_history
        (request_id, status_id, change_date)
    SELECT request_id, 1, request_date
    FROM sales.cancellation_request;


    -- Рассмотренные запросы

    INSERT INTO sales.cancellation_status_history
        (request_id, status_id, employee_id, change_date)
    SELECT r.request_id,
           CASE WHEN p.scenario = 9 THEN 2 ELSE 3 END,
           p.employee_id, DATEADD(day, 1, r.request_date)
    FROM sales.cancellation_request r
    JOIN #order_plan p ON p.order_id = r.order_id
    WHERE p.scenario IN (9, 2);


    -- Возвраты денежных средств

    INSERT INTO sales.payment (
        order_id, request_id, payment_date,
        amount, payment_method, payment_type
    )
    SELECT order_id, request_id, DATEADD(day, 1, request_date),
           approved_refund_amount, N'Безналичный', N'Возврат средств'
    FROM sales.cancellation_request
    WHERE approved_refund_amount > 0;


    -- Состояния платежей

    INSERT INTO sales.payment_status_history
        (payment_id, status_id, employee_id, change_date)
    SELECT p.payment_id, 1, o.employee_id, p.payment_date
    FROM sales.payment p
    JOIN #order_plan o ON o.order_id = p.order_id;


    -- Отмененные платежи

    INSERT INTO sales.payment_status_history
        (payment_id, status_id, employee_id, change_date)
    SELECT p.payment_id, 2, o.employee_id,
           DATEADD(day, 1, p.payment_date)
    FROM sales.payment p
    JOIN #order_plan o ON o.order_id = p.order_id
    WHERE o.scenario = 1;


    -- Отмененные заказы

    INSERT INTO sales.order_status_history
        (order_id, status_id, employee_id, change_date)
    SELECT order_id, 5, employee_id, DATEADD(day, 6, order_date)
    FROM #order_plan
    WHERE scenario = 9;


    -- Примерки

    INSERT INTO production.fitting (
        order_id, scheduled_datetime, purpose, result, status
    )
    SELECT order_id,
           CASE
               WHEN scenario IN (3, 4) THEN DATEADD(day, 3, @today)
               ELSE DATEADD(day, 6, order_date)
           END,
           N'Проверка посадки изделия',
           CASE WHEN scenario IN (5, 6, 7, 8)
                THEN N'Посадка согласована' END,
           CASE
               WHEN scenario IN (3, 4) THEN N'Запланирована'
               WHEN scenario = 9 THEN N'Отменена'
               ELSE N'Проведена'
           END
    FROM #order_plan
    WHERE scenario IN (3, 4, 5, 6, 7, 8, 9);


    -- Отзывы

    INSERT INTO sales.review
        (order_id, rating, review_text, publish_date)
    SELECT order_id, 3 + order_id % 3,
           CHOOSE(1 + order_id % 3,
               N'Хорошее качество пошива',
               N'Изделие соответствует ожиданиям',
               N'Заказом довольна'),
           DATEADD(day, 13, order_date)
    FROM #order_plan
    WHERE scenario IN (7, 8);


    DROP TABLE #order_plan;
    DROP TABLE #numbers;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;