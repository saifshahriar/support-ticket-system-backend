-- BEGIN cleanup
drop table if exists notifications;
drop table if exists feedback;
drop table if exists ticket_replies_storage;
drop table if exists ticket_replies;
drop table if exists tickets_storage;
drop table if exists tickets;
drop table if exists ticket_categories;
drop table if exists users;
drop table if exists accounts;

drop type if exists notification_type;
drop type if exists ticket_priority;
drop type if exists ticket_status;
drop type if exists user_role;
drop type if exists account_provider;
-- END cleanup


-- BEGIN reusable functions
create or replace function set_updated_at()
returns trigger as $$
begin
	new.updated_at = now();
	return new;
end;
$$ language plpgsql;
-- END reusable functions


-- BEGIN users
create type user_role as enum ('CUSTOMER', 'SUPPORT_AGENT', 'ADMIN');

create table users (
	id uuid primary key default gen_random_uuid(),
	firstname varchar(24) not null,
	lastname varchar(24) not null,
	handle varchar(16) not null unique,
	email varchar(256) not null unique,
	phone varchar(10) unique,
	email_verified boolean default false,
	phone_verified boolean default false,
	role user_role not null default 'CUSTOMER',
	created_at timestamptz not null default now(),
	updated_at timestamptz,

	constraint users_email_length_check
		check (char_length(email) >= 8),

	constraint users_phone_length_check
		check (char_length(phone) = 10)
);

create trigger users_updated_at
	before update on users
	for each row
execute function set_updated_at();
-- END users


-- BEGIN accounts
create type account_provider as enum (
	'EMAIL',
	'PHONE'
);

create table accounts (
	id uuid primary key default gen_random_uuid(),
	user_id uuid not null references users(id) on delete cascade,
	provider account_provider not null,
	provider_account_id text not null unique,
	password_hash text,
	created_at timestamptz not null default now(),
	updated_at timestamptz,

	constraint accounts_provider_identifier_unique
		unique (provider, provider_account_id),

	constraint accounts_user_provider_unique
		unique (user_id, provider),

	constraint accounts_password_hash_check
		check (
			(provider = 'EMAIL' and password_hash is not null)
			or
			(provider = 'PHONE' and password_hash is null)
		)
);

create trigger accounts_updated_at
	before update on accounts
	for each row
execute function set_updated_at();
-- END accounts


-- BEGIN tickets
create type ticket_status as enum (
	'OPEN',
	'IN_PROGRESS',
	'RESOLVED',
	'CLOSED'
);

create type ticket_priority as enum (
	'LOW',
	'MEDIUM',
	'HIGH'
);

create table ticket_categories (
	slug varchar(16) primary key,
	category_title varchar(64) not null unique,
	description text,
	created_at timestamptz not null default now(),
	updated_at timestamptz
);

create table tickets (
	id uuid primary key default gen_random_uuid(),
	user_id uuid not null references users(id) on delete cascade,
	agent_assigned_to uuid references users (id) on delete set null,
	title text not null,
	description text,
	category varchar(16) not null references ticket_categories(slug) on delete restrict,
	status ticket_status not null default 'OPEN',
	priority ticket_priority not null default 'LOW',
	created_at timestamptz not null default now(),
	updated_at timestamptz
);

create table tickets_storage (
	id uuid primary key default gen_random_uuid(),
	ticket_id uuid not null references tickets(id) on delete cascade,
	url text not null unique,
	created_at timestamptz not null default now(),
	updated_at timestamptz
);

create table ticket_replies (
	id uuid primary key default gen_random_uuid(),
	ticket_id uuid not null references tickets(id) on delete cascade,
	replied_by uuid not null references users(id) on delete cascade,
	reply_text text not null,
	created_at timestamptz not null default now(),
	updated_at timestamptz
);

create table ticket_replies_storage (
	id uuid primary key default gen_random_uuid(),
	reply_id uuid not null references ticket_replies(id) on delete cascade,
	url text not null unique,
	created_at timestamptz not null default now(),
	updated_at timestamptz
);

create table ticket_assignments (
	id uuid primary key default gen_random_uuid(),
	ticket_id uuid not null references tickets(id) on delete cascade,
	agent_id uuid not null references users(id) on delete restrict,
	assigned_by uuid references users(id) on delete set null,

	assigned_at timestamptz not null default now(),
	accepted_at timestamptz,
	rejected_at timestamptz,
	ended_at timestamptz
);

create table ticket_history (
	id uuid primary key default gen_random_uuid(),
	ticket_id uuid not null references tickets(id) on delete cascade,
	actor_id uuid references users(id) on delete set null,

	action varchar(32) not null,
	old_value jsonb,
	new_value jsonb,

	created_at timestamptz not null default now()
);

create trigger ticket_categories_updated_at
	before update on ticket_categories
	for each row
execute function set_updated_at();

create trigger tickets_updated_at
	before update on tickets
	for each row
execute function set_updated_at();

create trigger tickets_storage_updated_at
	before update on tickets_storage
	for each row
execute function set_updated_at();

create trigger ticket_replies_updated_at
	before update on ticket_replies
	for each row
execute function set_updated_at();

create trigger ticket_replies_storage_updated_at
	before update on ticket_replies_storage
	for each row
execute function set_updated_at();
-- END tickets

-- BEGIN notifications
create type notification_type as enum (
	'TICKET_STATUS_CHANGED',
	'AGENT_REPLIED',
	'TICKET_ASSIGNED'
);

create table notifications (
	id uuid primary key default gen_random_uuid(),
	ticket_id uuid not null references tickets(id) on delete cascade,
	user_id uuid not null references users(id) on delete cascade,
	message text not null,
	type notification_type not null,
	is_read boolean not null default false,
	created_at timestamptz not null default now(),
	read_at timestamptz

	constraint notifications_read_at_check
	check (
		(is_read = false and read_at is null)
		or
		(is_read = true and read_at is not null)
	)
);
-- END notifications

-- BEGIN feedback
create table feedback (
	id uuid primary key default gen_random_uuid(),
	ticket_id uuid references tickets(id) on delete set null,
	user_id uuid references users(id) on delete set null,
	agent_assigned_to uuid references users(id) on delete set null,
	star int not null default 0,
	feedback text,
	created_at timestamptz not null default now(),
	updated_at timestamptz,

	constraint feedback_star_check
		check (star between 1 and 5)
);

create trigger feedback_updated_at
	before update on feedback
	for each row
execute function set_updated_at();
-- END notifications
