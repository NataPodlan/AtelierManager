ALTER TABLE sales.application
ADD CONSTRAINT fk_application_client
FOREIGN KEY (client_id) REFERENCES sales.client (client_id);

ALTER TABLE sales.application
ADD CONSTRAINT fk_application_model
FOREIGN KEY (model_id) REFERENCES sales.model (model_id)
ON DELETE SET NULL;

ALTER TABLE sales.application_status_history
ADD CONSTRAINT fk_application_history_status
FOREIGN KEY (status_id) REFERENCES dbo.application_status (status_id);

ALTER TABLE sales.application_status_history
ADD CONSTRAINT fk_application_history_application
FOREIGN KEY (application_id) REFERENCES sales.application (application_id)
ON DELETE CASCADE;

ALTER TABLE sales.application_status_history
ADD CONSTRAINT fk_application_history_employee
FOREIGN KEY (employee_id) REFERENCES hr.employee (employee_id)
ON DELETE SET NULL;

ALTER TABLE sales.cancellation_request
ADD CONSTRAINT fk_cancellation_request_order
FOREIGN KEY (order_id) REFERENCES sales.customer_order (order_id);

ALTER TABLE sales.cancellation_status_history
ADD CONSTRAINT fk_cancellation_history_request
FOREIGN KEY (request_id) REFERENCES sales.cancellation_request (request_id)
ON DELETE CASCADE;

ALTER TABLE sales.cancellation_status_history
ADD CONSTRAINT fk_cancellation_history_status
FOREIGN KEY (status_id) REFERENCES dbo.cancellation_status (status_id);

ALTER TABLE sales.cancellation_status_history
ADD CONSTRAINT fk_cancellation_history_employee
FOREIGN KEY (employee_id) REFERENCES hr.employee (employee_id)
ON DELETE SET NULL;

ALTER TABLE sales.customer_order
ADD CONSTRAINT fk_order_application
FOREIGN KEY (application_id) REFERENCES sales.application (application_id);

ALTER TABLE hr.employee
ADD CONSTRAINT fk_employee_position
FOREIGN KEY (position_id) REFERENCES hr.position (position_id);

ALTER TABLE production.fitting
ADD CONSTRAINT fk_fitting_order
FOREIGN KEY (order_id) REFERENCES sales.customer_order (order_id);

ALTER TABLE sales.model
ADD CONSTRAINT fk_model_category
FOREIGN KEY (category_id) REFERENCES dbo.model_category (category_id);

ALTER TABLE sales.order_status_history
ADD CONSTRAINT fk_order_history_order
FOREIGN KEY (order_id) REFERENCES sales.customer_order (order_id)
ON DELETE CASCADE;

ALTER TABLE sales.order_status_history
ADD CONSTRAINT fk_order_history_status
FOREIGN KEY (status_id) REFERENCES dbo.order_status (status_id);

ALTER TABLE sales.order_status_history
ADD CONSTRAINT fk_order_history_employee
FOREIGN KEY (employee_id) REFERENCES hr.employee (employee_id);

ALTER TABLE sales.payment
ADD CONSTRAINT fk_payment_order
FOREIGN KEY (order_id) REFERENCES sales.customer_order (order_id);

ALTER TABLE sales.payment
ADD CONSTRAINT fk_payment_request
FOREIGN KEY (request_id) REFERENCES sales.cancellation_request (request_id);

ALTER TABLE sales.payment_status_history
ADD CONSTRAINT fk_payment_history_payment
FOREIGN KEY (payment_id) REFERENCES sales.payment (payment_id)
ON DELETE CASCADE;

ALTER TABLE sales.payment_status_history
ADD CONSTRAINT fk_payment_history_status
FOREIGN KEY (status_id) REFERENCES dbo.payment_status (status_id);

ALTER TABLE sales.payment_status_history
ADD CONSTRAINT fk_payment_history_employee
FOREIGN KEY (employee_id) REFERENCES hr.employee (employee_id);

ALTER TABLE production.production_task
ADD CONSTRAINT fk_production_task_order
FOREIGN KEY (order_id) REFERENCES sales.customer_order (order_id);

ALTER TABLE sales.review
ADD CONSTRAINT fk_review_order
FOREIGN KEY (order_id) REFERENCES sales.customer_order (order_id)
ON DELETE CASCADE;

ALTER TABLE production.stage_assignment
ADD CONSTRAINT fk_stage_assignment_task
FOREIGN KEY (task_id) REFERENCES production.production_task (task_id)
ON DELETE CASCADE;

ALTER TABLE production.stage_assignment
ADD CONSTRAINT fk_stage_assignment_employee
FOREIGN KEY (employee_id) REFERENCES hr.employee (employee_id);