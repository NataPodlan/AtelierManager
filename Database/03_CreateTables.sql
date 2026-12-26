CREATE TABLE sales.application (
    application_id int IDENTITY(1,1) PRIMARY KEY,
    application_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    requirements nvarchar(500) NOT NULL,
    preferred_material nvarchar(100) NULL,
    preferred_color nvarchar(50) NULL,
    sketch nvarchar(255) NULL,
    desired_deadline date NULL,
    client_id int NOT NULL,
    model_id int NULL
);

CREATE TABLE dbo.application_status (
    status_id int IDENTITY(1,1) PRIMARY KEY,
    status_name nvarchar(30) NOT NULL UNIQUE
        CHECK (status_name IN
            (N'Новая', N'Одобрена', N'Отклонена', N'Отменена'))
);

CREATE TABLE sales.application_status_history (
    history_id int IDENTITY(1,1) PRIMARY KEY,
    change_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    comment nvarchar(300) NULL,
    status_id int NOT NULL,
    application_id int NOT NULL,
    employee_id int NULL
);

CREATE TABLE sales.cancellation_request (
    request_id int IDENTITY(1,1) PRIMARY KEY,
    request_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    reason nvarchar(255) NOT NULL,
    approved_refund_amount decimal(10,2) NULL
        CHECK (approved_refund_amount >= 0),
    order_id int NOT NULL UNIQUE
);

CREATE TABLE dbo.cancellation_status (
    status_id int IDENTITY(1,1) PRIMARY KEY,
    status_name nvarchar(30) NOT NULL UNIQUE
        CHECK (status_name IN
            (N'На рассмотрении', N'Одобрен', N'Отклонен'))
);

CREATE TABLE sales.cancellation_status_history (
    history_id int IDENTITY(1,1) PRIMARY KEY,
    change_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    comment nvarchar(300) NULL,
    request_id int NOT NULL,
    status_id int NOT NULL,
    employee_id int NULL
);

CREATE TABLE sales.client (
    client_id int IDENTITY(1,1) PRIMARY KEY,
    full_name nvarchar(150) NOT NULL,
    birth_date date NULL,
    phone nvarchar(20) NOT NULL,
    email nvarchar(100) NOT NULL UNIQUE,
    address nvarchar(255) NOT NULL,
    registration_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    individual_measurements nvarchar(500) NULL,
    status nvarchar(20) NOT NULL
        CHECK (status IN
            (N'Новый', N'Обычный', N'VIP', N'Черный список'))
);

CREATE TABLE sales.customer_order (
    order_id int IDENTITY(1,1) PRIMARY KEY,
    order_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    characteristics nvarchar(500) NOT NULL,
    material nvarchar(100) NOT NULL,
    color nvarchar(50) NOT NULL,
    individual_measurements nvarchar(500) NOT NULL,
    sewing_features nvarchar(500) NULL,
    total_cost decimal(10,2) NOT NULL CHECK (total_cost > 0),
    planned_ready_date date NOT NULL,
    application_id int NOT NULL UNIQUE,
    CHECK (planned_ready_date >= CAST(order_date AS date))
);

CREATE TABLE hr.employee (
    employee_id int IDENTITY(1,1) PRIMARY KEY,
    full_name nvarchar(150) NOT NULL,
    position_id int NOT NULL
);

CREATE TABLE production.fitting (
    fitting_id int IDENTITY(1,1) PRIMARY KEY,
    scheduled_datetime datetime2(0) NOT NULL,
    purpose nvarchar(300) NULL,
    result nvarchar(500) NULL,
    status nvarchar(20) NOT NULL
        CHECK (status IN
            (N'Запланирована', N'Проведена', N'Отменена')),
    order_id int NOT NULL,
    CHECK (result IS NULL OR status = N'Проведена')
);

CREATE TABLE sales.model (
    model_id int IDENTITY(1,1) PRIMARY KEY,
    model_name nvarchar(100) NOT NULL,
    description nvarchar(500) NULL,
    sketch nvarchar(255) NULL,
    recommended_materials nvarchar(500) NULL,
    base_price decimal(10,2) NOT NULL CHECK (base_price >= 0),
    category_id int NOT NULL
);

CREATE TABLE dbo.model_category (
    category_id int IDENTITY(1,1) PRIMARY KEY,
    category_name nvarchar(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.order_status (
    status_id int IDENTITY(1,1) PRIMARY KEY,
    status_name nvarchar(30) NOT NULL UNIQUE
        CHECK (status_name IN (
            N'Ожидает предоплаты',
            N'В производстве',
            N'Готов',
            N'Выдан',
            N'Отменен'
        ))
);

CREATE TABLE sales.order_status_history (
    history_id int IDENTITY(1,1) PRIMARY KEY,
    change_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    comment nvarchar(300) NULL,
    order_id int NOT NULL,
    status_id int NOT NULL,
    employee_id int NOT NULL
);

CREATE TABLE sales.payment (
    payment_id int IDENTITY(1,1) PRIMARY KEY,
    payment_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    amount decimal(10,2) NOT NULL CHECK (amount > 0),
    payment_method nvarchar(50) NOT NULL
        CHECK (payment_method IN (N'Наличный', N'Безналичный')),
    payment_type nvarchar(30) NOT NULL
        CHECK (payment_type IN (
            N'Предоплата', N'Окончательный расчет', N'Возврат средств'
        )),
    order_id int NOT NULL,
    request_id int NULL,
    CHECK (
        (payment_type = N'Возврат средств' AND request_id IS NOT NULL)
        OR
        (payment_type <> N'Возврат средств' AND request_id IS NULL)
    )
);

CREATE TABLE dbo.payment_status (
    status_id int IDENTITY(1,1) PRIMARY KEY,
    status_name nvarchar(30) NOT NULL UNIQUE
        CHECK (status_name IN (N'Проведен', N'Отменен'))
);

CREATE TABLE sales.payment_status_history (
    history_id int IDENTITY(1,1) PRIMARY KEY,
    change_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    comment nvarchar(300) NULL,
    payment_id int NOT NULL,
    status_id int NOT NULL,
    employee_id int NOT NULL
);

CREATE TABLE hr.position (
    position_id int IDENTITY(1,1) PRIMARY KEY,
    position_name nvarchar(50) NOT NULL UNIQUE
        CHECK (position_name IN
            (N'Менеджер', N'Раскройщик', N'Швея'))
);

CREATE TABLE production.production_task (
    task_id int IDENTITY(1,1) PRIMARY KEY,
    creation_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    instructions nvarchar(500) NOT NULL,
    transfer_to_production_date datetime2(0) NULL,
    order_id int NOT NULL UNIQUE,
    CHECK (
        transfer_to_production_date IS NULL
        OR transfer_to_production_date >= creation_date
    )
);

CREATE TABLE sales.review (
    review_id int IDENTITY(1,1) PRIMARY KEY,
    rating int NOT NULL CHECK (rating BETWEEN 1 AND 5),
    review_text nvarchar(1000) NULL,
    publish_date datetime2(0) NOT NULL DEFAULT GETDATE(),
    order_id int NOT NULL UNIQUE
);

CREATE TABLE production.stage_assignment (
    assignment_id int IDENTITY(1,1) PRIMARY KEY,
    stage_name nvarchar(30) NOT NULL
        CHECK (stage_name IN (N'Раскрой', N'Пошив')),
    start_date date NULL,
    end_date date NULL,
    task_id int NOT NULL,
    employee_id int NOT NULL,
    UNIQUE (task_id, stage_name),
    CHECK (
        end_date IS NULL
        OR (start_date IS NOT NULL AND end_date >= start_date)
    )
);