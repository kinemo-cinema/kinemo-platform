WITH configured_plans AS (
    INSERT INTO subscription_plans (plan_type, name, price, max_screens, created_at, updated_at)
    VALUES ('Starter', 'Starter', 490, 3, now(), now()),
           ('Growth', 'Growth', 1190, 12, now(), now())
    ON CONFLICT (name) DO UPDATE SET name = EXCLUDED.name
    RETURNING id, name, price, max_screens
), assigned_subscription AS (
    INSERT INTO subscriptions (cinema_id, plan_id, status, start_date, end_date, created_at, updated_at)
    SELECT 1, plan.id, 'Active', now(), now() + interval '1 month', now(), now()
    FROM configured_plans plan
    WHERE NOT EXISTS (
        SELECT 1 FROM subscriptions existing
        WHERE existing.cinema_id = 1 AND existing.status = 'Active' AND existing.end_date > now()
    )
    ORDER BY plan.price DESC
    LIMIT 1
    RETURNING id, cinema_id, plan_id, status, start_date, end_date
)
SELECT subscription.id, subscription.cinema_id, plan.name AS plan, plan.price, plan.max_screens,
       subscription.status, subscription.start_date, subscription.end_date
FROM assigned_subscription subscription
JOIN configured_plans plan ON plan.id = subscription.plan_id;
