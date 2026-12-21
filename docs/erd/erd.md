# ER Diagram

## SVG

![SVG ERD](./support_ticket_erd.svg)

## Mermaid

```mermaid
erDiagram
    users ||--|{ accounts : "has accounts"
    tickets ||--o{ tickets_storage : "has files"
    tickets ||--o{ ticket_replies : "has replies"
    tickets ||--o{ ticket_assignments : "has assignments"
    tickets ||--|{ ticket_history : "has history"
    tickets ||--o{ notifications : triggers
    tickets |o--o| feedback : "is rated by"
    ticket_categories ||--o{ tickets : classifies
    ticket_replies ||--o{ ticket_replies_storage : "has files"
    users ||--o{ tickets : submits
    users |o--o{ tickets : "is assigned"
    users ||--o{ ticket_replies : writes
    users ||--o{ ticket_assignments : "works on"
    users |o--o{ ticket_assignments : assigns
    users |o--o{ ticket_history : "acts in"
    users ||--o{ notifications : receives
    users |o--o{ feedback : gives
    users |o--o{ feedback : "is rated as agent"

    users {
        uuid id PK
        varchar handle UK
        varchar email UK
        varchar phone UK
        boolean email_verified
        boolean phone_verified
        user_role role
    }

    accounts {
        uuid id PK
        uuid user_id FK
        account_provider provider
        text provider_account_id UK
        text password_hash
    }

    ticket_categories {
        varchar slug PK
        varchar category_title UK
    }

    tickets {
        uuid id PK
        uuid user_id FK
        uuid agent_assigned_to FK
        varchar category FK
        ticket_status status
        ticket_priority priority
    }

    tickets_storage {
        uuid id PK
        uuid ticket_id FK
        text url UK
    }

    ticket_replies {
        uuid id PK
        uuid ticket_id FK
        uuid replied_by FK
    }

    ticket_replies_storage {
        uuid id PK
        uuid reply_id FK
        text url UK
    }

    ticket_assignments {
        uuid id PK
        uuid ticket_id FK
        uuid agent_id FK
        uuid assigned_by FK
    }

    ticket_history {
        uuid id PK
        uuid ticket_id FK
        uuid actor_id FK
        varchar action
    }

    notifications {
        uuid id PK
        uuid ticket_id FK
        uuid user_id FK
        notification_type type
        boolean is_read
    }

    feedback {
        uuid id PK
        uuid ticket_id FK
        uuid user_id FK
        uuid agent_assigned_to FK
        int star
    }
```

## Relationships

| #   | Relationship      | Parent table        | Child table              | FK column (in child) | Parent has (child count) | Child belongs to (parent count) | On delete |
| --- | ----------------- | ------------------- | ------------------------ | -------------------- | ------------------------ | ------------------------------- | --------- |
| 1   | submits           | `users`             | `tickets`                | `user_id`            | 0..N                     | exactly 1                       | CASCADE   |
| 2   | is assigned       | `users`             | `tickets`                | `agent_assigned_to`  | 0..N                     | 0..1                            | SET NULL  |
| 3   | classifies        | `ticket_categories` | `tickets`                | `category`           | 0..N                     | exactly 1                       | RESTRICT  |
| 4   | has files         | `tickets`           | `tickets_storage`        | `ticket_id`          | 0..N                     | exactly 1                       | CASCADE   |
| 5   | has replies       | `tickets`           | `ticket_replies`         | `ticket_id`          | 0..N                     | exactly 1                       | CASCADE   |
| 6   | writes            | `users`             | `ticket_replies`         | `replied_by`         | 0..N                     | exactly 1                       | CASCADE   |
| 7   | has files         | `ticket_replies`    | `ticket_replies_storage` | `reply_id`           | 0..N                     | exactly 1                       | CASCADE   |
| 8   | has assignments   | `tickets`           | `ticket_assignments`     | `ticket_id`          | 0..N                     | exactly 1                       | CASCADE   |
| 9   | works on          | `users`             | `ticket_assignments`     | `agent_id`           | 0..N                     | exactly 1                       | RESTRICT  |
| 10  | assigns           | `users`             | `ticket_assignments`     | `assigned_by`        | 0..N                     | 0..1                            | SET NULL  |
| 11  | has history       | `tickets`           | `ticket_history`         | `ticket_id`          | 1..N                     | exactly 1                       | CASCADE   |
| 12  | acts in           | `users`             | `ticket_history`         | `actor_id`           | 0..N                     | 0..1                            | SET NULL  |
| 13  | triggers          | `tickets`           | `notifications`          | `ticket_id`          | 0..N                     | exactly 1                       | CASCADE   |
| 14  | receives          | `users`             | `notifications`          | `user_id`            | 0..N                     | exactly 1                       | CASCADE   |
| 15  | is rated by       | `tickets`           | `feedback`               | `ticket_id`          | 0..1                     | 0..1                            | SET NULL  |
| 16  | gives             | `users`             | `feedback`               | `user_id`            | 0..N                     | 0..1                            | SET NULL  |
| 17  | is rated as agent | `users`             | `feedback`               | `agent_assigned_to`  | 0..N                     | 0..1                            | SET NULL  |
| 18  | has accounts      | `users`             | `accounts`               | `user_id`            | 1..N                     | exactly 1                       | CASCADE   |
