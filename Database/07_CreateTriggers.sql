
-- Срабатывает после добавления заказа 
-- (указание статуса «Ожидаем предоплаты» и ответственного менеджера)

CREATE OR ALTER TRIGGER sales.trg_order_initial_status
ON sales.customer_order
AFTER INSERT
AS
BEGIN
    INSERT INTO sales.order_status_history
        (order_id, status_id, employee_id, change_date, comment)
    SELECT i.order_id,
           (SELECT status_id
            FROM dbo.order_status
            WHERE status_name = N'Ожидает предоплаты'),
           h.employee_id,
           i.order_date,
           N'Заказ оформлен'
    FROM inserted i
    OUTER APPLY (
        SELECT TOP (1) employee_id
        FROM sales.application_status_history
        WHERE application_id = i.application_id
        ORDER BY change_date DESC, history_id DESC
    ) h;
END;
GO

-- Срабатывает после изменения сведений о производственном этапе
-- (установка статуса заказа "Готов" после завершения всех произв.этапов)

CREATE OR ALTER TRIGGER production.trg_stage_assignment_completed
ON production.stage_assignment
AFTER UPDATE
AS
BEGIN
    INSERT INTO sales.order_status_history
        (order_id, status_id, employee_id, comment)
    SELECT DISTINCT t.order_id,
           (SELECT status_id
            FROM dbo.order_status
            WHERE status_name = N'Готов'),
           m.employee_id,
           N'Все этапы производства завершены'
    FROM inserted i
    JOIN deleted d ON d.assignment_id = i.assignment_id
    JOIN production.production_task t ON t.task_id = i.task_id
    JOIN sales.vw_order_manager m ON m.order_id = t.order_id
    WHERE d.end_date IS NULL
      AND i.end_date IS NOT NULL
      AND (
          SELECT COUNT(*)
          FROM production.stage_assignment a
          WHERE a.task_id = t.task_id
            AND a.end_date IS NOT NULL
      ) = 2;
END;
GO

-- Срабатывает после добавления записи в историю состояний заказа
-- (изменение статуса клиента с "Новый" на "Обычный" после выдачи заказа)

CREATE TRIGGER sales.trg_client_status_after_order_issue
ON sales.order_status_history
AFTER INSERT
AS
BEGIN
    UPDATE c
    SET status = N'Обычный'
    FROM sales.client c
    JOIN sales.application a ON a.client_id = c.client_id
    JOIN sales.customer_order o ON o.application_id = a.application_id
    JOIN inserted i ON i.order_id = o.order_id
    JOIN dbo.order_status s ON s.status_id = i.status_id
    WHERE s.status_name = N'Выдан'
      AND c.status = N'Новый';
END;
GO