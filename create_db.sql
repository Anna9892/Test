CREATE SCHEMA test_schema;

SET SEARCH_PATH TO test_schema;

CREATE TABLE test_users (
id SERIAL PRIMARY KEY,              -- Автоматический ID
name TEXT NOT NULL,      -- Имя пользователя
is_driver BOOLEAN DEFAULT FALSE
);

CREATE TABLE table_products(
id SERIAL PRIMARY KEY,
item_name TEXT NOT NUll,
quantity TEXT,
price NUMERIC DEFAULT 0 CHECK (price >= 0),
is_purchased BOOLEAN DEFAULT FALSE,
user_id INTEGER NULL,
FOREIGN KEY (user_id) REFERENCES test_users(id)ON DELETE CASCADE
);

CREATE TABLE table_authors (
id SERIAL PRIMARY KEY,
name TEXT NOT NULL,
bio TEXT
);

CREATE TABLE table_posts (
id SERIAL PRIMARY KEY,
title TEXT NOT NULL,
content TEXT,
author_id INTEGER REFERENCES table_authors(id)
);
SELECT table_catalog, table_schema, table_name
FROM information_schema.tables
WHERE table_name = 'table_authors';

SELECT tablename
FROM pg_catalog.pg_tables
WHERE schemaname = 'public';

CREATE TABLE table_authors (
id SERIAL PRIMARY KEY,
name TEXT NOT NULL,
bio TEXT
);

CREATE TABLE table_posts (
id SERIAL PRIMARY KEY,
title TEXT NOT NULL,
content TEXT,
author_id INTEGER REFERENCES table_authors(id)
);

