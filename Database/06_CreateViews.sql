
-- Представления текущих состояний

CREATE VIEW sales.vw_application_current_status AS
SELECT a.application_id, h.status_id, s.status_name
FROM sales.application a
CROSS APPLY (
    SELECT TOP (1) status_id
    FROM sales.application_status_history
    WHERE application_id = a.application_id
    ORDER BY change_date DESC, history_id DESC
) h
JOIN dbo.application_status s ON s.status_id = h.status_id;
GO

CREATE VIEW sales.vw_order_current_status AS
SELECT o.order_id, h.status_id, s.status_name
FROM sales.customer_order o
CROSS APPLY (
    SELECT TOP (1) status_id
    FROM sales.order_status_history
    WHERE order_id = o.order_id
    ORDER BY change_date DESC, history_id DESC
) h
JOIN dbo.order_status s ON s.status_id = h.status_id;
GO

CREATE VIEW sales.vw_payment_current_status AS
SELECT p.payment_id, h.status_id, s.status_name
FROM sales.payment p
CROSS APPLY (
    SELECT TOP (1) status_id
    FROM sales.payment_status_history
    WHERE payment_id = p.payment_id
    ORDER BY change_date DESC, history_id DESC
) h
JOIN dbo.payment_status s ON s.status_id = h.status_id;
GO

CREATE VIEW sales.vw_cancellation_current_status AS
SELECT r.request_id, h.status_id, s.status_name
FROM sales.cancellation_request r
CROSS APPLY (
    SELECT TOP (1) status_id
    FROM sales.cancellation_status_history
    WHERE request_id = r.request_id
    ORDER BY change_date DESC, history_id DESC
) h
JOIN dbo.cancellation_status s ON s.status_id = h.status_id;
GO

-- Определяет ответственного менеджера заказа

CREATE VIEW sales.vw_order_manager AS
SELECT o.order_id, h.employee_id, e.full_name, p.position_name
FROM sales.customer_order o
CROSS APPLY (
    SELECT TOP (1) h.employee_id
    FROM sales.order_status_history h
    JOIN dbo.order_status s ON s.status_id = h.status_id
    WHERE h.order_id = o.order_id
      AND s.status_name = N'Ожидает предоплаты'
    ORDER BY h.change_date, h.history_id
) h
JOIN hr.employee e ON e.employee_id = h.employee_id
JOIN hr.position p ON p.position_id = e.position_id;
GO

-- Получает сведения о проведенных платежах 
-- с учетом возвратов денежных средств

CREATE VIEW sales.vw_conducted_payment AS
SELECT p.payment_id, p.order_id, p.payment_date,
       p.payment_type, p.amount,
       CASE
           WHEN p.payment_type = N'Возврат средств' THEN -p.amount
           ELSE p.amount
       END AS signed_amount
FROM sales.payment p
JOIN sales.vw_payment_current_status s
    ON s.payment_id = p.payment_id
WHERE s.status_name = N'Проведен';
GO

-- Объединяет основные сведения, 
-- необходимые при выполнении операций с заказом

CREATE VIEW sales.vw_order_context AS
SELECT o.order_id, s.status_name, m.employee_id,
       COALESCE(p.paid_amount, 0) AS paid_amount
FROM sales.customer_order o
LEFT JOIN sales.vw_order_current_status s ON s.order_id = o.order_id
LEFT JOIN sales.vw_order_manager m
    ON m.order_id = o.order_id AND m.position_name = N'Менеджер'
OUTER APPLY (
    SELECT SUM(signed_amount) AS paid_amount
    FROM sales.vw_conducted_payment
    WHERE order_id = o.order_id
) p;
GO