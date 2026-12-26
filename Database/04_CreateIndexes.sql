CREATE INDEX ix_application_client
ON sales.application (client_id);

CREATE INDEX ix_application_model
ON sales.application (model_id);

CREATE INDEX ix_application_history_status
ON sales.application_status_history (status_id);

CREATE INDEX ix_application_history_application
ON sales.application_status_history
(application_id, change_date DESC, history_id DESC)
INCLUDE (status_id, employee_id);

CREATE INDEX ix_application_history_employee
ON sales.application_status_history (employee_id);

CREATE INDEX ix_cancellation_history_request
ON sales.cancellation_status_history
(request_id, change_date DESC, history_id DESC)
INCLUDE (status_id, employee_id);

CREATE INDEX ix_cancellation_history_status
ON sales.cancellation_status_history (status_id);

CREATE INDEX ix_cancellation_history_employee
ON sales.cancellation_status_history (employee_id);

CREATE INDEX ix_employee_position
ON hr.employee (position_id);

CREATE INDEX ix_fitting_order
ON production.fitting (order_id);

CREATE INDEX ix_model_category
ON sales.model (category_id);

CREATE INDEX ix_order_history_order
ON sales.order_status_history
(order_id, change_date DESC, history_id DESC)
INCLUDE (status_id, employee_id);

CREATE INDEX ix_order_history_status
ON sales.order_status_history (status_id);

CREATE INDEX ix_order_history_employee
ON sales.order_status_history (employee_id);

CREATE INDEX ix_payment_order
ON sales.payment (order_id);

CREATE UNIQUE INDEX ux_payment_request
ON sales.payment (request_id)
WHERE request_id IS NOT NULL;

CREATE INDEX ix_payment_history_payment
ON sales.payment_status_history
(payment_id, change_date DESC, history_id DESC)
INCLUDE (status_id, employee_id);

CREATE INDEX ix_payment_history_status
ON sales.payment_status_history (status_id);

CREATE INDEX ix_payment_history_employee
ON sales.payment_status_history (employee_id);

CREATE INDEX ix_stage_assignment_employee
ON production.stage_assignment (employee_id);