CREATE TABLE table_persons(
    id INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
    last_name TEXT NOT NULL,
    first_name TEXT NOT NULL,
    patronymic TEXT NULL,
    date_of_birth TEXT NOT NULL
);

INSERT INTO table_persons(last_name,first_name,patronymic,date_of_birth)
VALUES ('Иванов','Петр',NULL,'1980-04-23'),
       ('Алексеев','Сергей', 'Анатольевич','1756.3.15');