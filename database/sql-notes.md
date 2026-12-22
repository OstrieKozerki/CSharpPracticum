# SQL notes

Учебная БД: `PracticeDB`. Скрипт создания — `init.sql`.
Все запросы выполнялись в SSMS.

---

## Task 01 — Создание базы и таблиц

### SQL

```sql
USE PracticeDB;
SELECT name FROM sys.tables ORDER BY name;
```

### Результат

```
Departments
EmployeeProjects
Employees
Projects
```

### Вывод

База `PracticeDB` создана. 4 таблицы: `Departments`, `Employees`, `Projects`, `EmployeeProjects`.  
Первичные ключи: `DepartmentId`, `EmployeeId`, `ProjectId`, составной `(EmployeeId, ProjectId)`.  
Внешние ключи: `Employees.DepartmentId → Departments`, `Employees.ManagerId → Employees`, `EmployeeProjects.EmployeeId → Employees`, `EmployeeProjects.ProjectId → Projects`.

---

## Task 02 — INSERT: заполнение данными + проверка на правильность заполнения

### SQL

```sql
USE PracticeDB;
SELECT 'Departments' AS T, COUNT(*) AS C FROM Departments
UNION ALL SELECT 'Employees', COUNT(*) FROM Employees
UNION ALL SELECT 'Projects', COUNT(*) FROM Projects
UNION ALL SELECT 'EmployeeProjects', COUNT(*) FROM EmployeeProjects;
```

### Результат

```
Departments        4
Employees          10
Projects           5
EmployeeProjects   14
```

### Вывод

Данные загружены через `INSERT INTO ... VALUES` (несколько строк в одном запросе).  
Количество строк совпадает с ожидаемым.

---

## Task 03 — SELECT + WHERE

### SQL

```sql
-- 1. Зарплата > 50000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary > 50000;

-- 2. Нанятые в 2023
SELECT EmployeeId, EmployeeName, HireDate
FROM Employees
WHERE YEAR(HireDate) = 2023;

-- 3. Имя начинается на «А»
SELECT EmployeeId, EmployeeName
FROM Employees
WHERE EmployeeName LIKE N'А%';

-- 4. Отдел 2
SELECT EmployeeId, EmployeeName, DepartmentId
FROM Employees
WHERE DepartmentId = 2;

-- 5. Зарплата 40000–60000
SELECT EmployeeId, EmployeeName, Salary
FROM Employees
WHERE Salary BETWEEN 40000 AND 60000;
```

### Результат

- Запрос 1: 6 сотрудников (Анна, Пётр, Мария, Ольга, Дмитрий, Алексей).
- Запрос 2: 2 сотрудника (Иван Петров, Елена Волкова).
- Запрос 3: 2 сотрудника (Анна Иванова, Алексей Лебедев).
- Запрос 4: 4 сотрудника (Ольга, Дмитрий, Елена, ...).
- Запрос 5: 4 сотрудника (Мария, Иван, Дмитрий, Елена).

### Вывод

`WHERE` фильтрует строки; `YEAR()` извлекает год из `DATE`; `LIKE N'А%'` — шаблон; `BETWEEN` включает границы.

---

## Task 04 — ORDER BY + TOP

### SQL

```sql
-- Топ-3 по зарплате
SELECT TOP (3) EmployeeName, Salary
FROM Employees
ORDER BY Salary DESC;

-- Топ-5 самых давних по HireDate
SELECT TOP (5) EmployeeName, HireDate
FROM Employees
ORDER BY HireDate ASC;

-- Сортировка по отделу (возр), затем по зарплате (убыв)
SELECT EmployeeName, DepartmentId, Salary
FROM Employees
ORDER BY DepartmentId ASC, Salary DESC;
```

### Результат

- Топ-3: Алексей Лебедев (90000), Пётр Сидоров (72000), Анна Иванова (65000).
- Топ-5 по HireDate: Алексей Лебедев (2018), Пётр Сидоров (2019), Анна Иванова (2020), Ольга Смирнова (2020), Мария Кузнецова (2021).
- Сортировка по отделу + зарплате — корректная.

### Вывод

`TOP (n)` ограничивает число строк; `ORDER BY` задаёт порядок; несколько полей — сортировка по приоритету.

---

## Task 05 — Агрегация

### SQL

```sql
SELECT
COUNT(*) AS TotalEmployees,
SUM(Salary) AS SumSalary,
ROUND(AVG(Salary), 2) AS AvgSalary,
MIN(Salary) AS MinSalary,
MAX(Salary) AS MaxSalary,
SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS Over50000
FROM Employees;
```

### Результат

```
TotalEmployees = 10
SumSalary = 589000.00
AvgSalary = 58900.00
MinSalary = 43000.00
MaxSalary = 90000.00
Over50000 = 6
```

### Вывод

Агрегатные функции `COUNT/SUM/AVG/MIN/MAX` считают по всем строкам; `ROUND` округляет до 2 знаков; `CASE` внутри `SUM` — условный подсчёт.

---

## Task 06 — GROUP BY

### SQL

```sql
SELECT
    DepartmentId,
    COUNT(*)                 AS EmployeeCount,
    ROUND(AVG(Salary), 2)    AS AvgSalary,
    SUM(Salary)              AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSalary DESC;
```

### Результат

| DepartmentId | EmployeeCount | AvgSalary | TotalSalary |
|---|---|---|---|
| 4 | 1 | 90000.00 | 90000.00 |
| 1 | 4 | 60000.00 | 240000.00 |
| 2 | 3 | 57000.00 | 171000.00 |
| 3 | 2 | 44000.00 | 88000.00 |

### Вывод

`GROUP BY` группирует строки по отделу; агрегаты считаются по каждой группе; `ORDER BY AvgSalary DESC` сортирует группы.

---

## Task 07 — GROUP BY + HAVING

### SQL

```sql
SELECT DepartmentId, COUNT(*) AS EmployeeCount
FROM Employees
GROUP BY DepartmentId
HAVING COUNT(*) > 2;

SELECT DepartmentId, ROUND(AVG(Salary), 2) AS AvgSalary
FROM Employees
GROUP BY DepartmentId
HAVING AVG(Salary) > 55000;

SELECT DepartmentId, SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
HAVING SUM(Salary) > 150000;
```

### Результат

- `COUNT > 2`: отделы 1 (4 сотрудника) и 2 (3 сотрудника).
- `AVG > 55000`: отделы 4 (90000) и 1 (60000).
- `SUM > 150000`: отделы 1 (240000) и 2 (171000).

### Вывод

`HAVING` фильтрует **группы** после `GROUP BY` (в отличие от `WHERE`, который фильтрует строки до группировки).

---

## Task 08 — INNER JOIN

### SQL

```sql
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName ASC, e.Salary DESC;
```

### Результат

10 строк: у каждого сотрудника есть название отдела, строки без отдела отсутствуют.

### Вывод

`INNER JOIN` возвращает только строки, где есть совпадение по ключу в обеих таблицах.

---

## Task 09 — LEFT JOIN

### SQL

```sql
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL;
```

### Результат

Сотрудники без проектов: `Наталья Соколова` (EmployeeId = 9).

### Вывод

`LEFT JOIN` сохраняет все строки левой таблицы; `IS NULL` по правой — признак отсутствия связанных записей.

---

## Task 10 — Множественный JOIN

### SQL

```sql
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
INNER JOIN Departments d      ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p          ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName ASC, e.EmployeeName ASC, p.ProjectName ASC;
```

### Результат

14 строк — каждое назначение с именем сотрудника, отделом, проектом и часами.

### Вывод

Множественный `JOIN` соединяет 4 таблицы по цепочке внешних ключей.

---

## Task 11 — Self-join: иерархия руководителей

### SQL

```sql
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId
ORDER BY e.EmployeeId;
```

### Результат

Для сотрудников с `ManagerId` указан руководитель; для остальных — `ManagerName = NULL`.

### Вывод

Self-join — соединение таблицы с самой собой через алиасы (`e`, `m`).

---

## Task 12 — Подзапросы в WHERE

### SQL

```sql
SELECT EmployeeName, Salary
FROM Employees
WHERE Salary > (SELECT AVG(Salary) FROM Employees);

SELECT EmployeeName, Salary
FROM Employees
WHERE Salary = (SELECT MAX(Salary) FROM Employees);
```

### Результат

- Выше средней зарплаты: 5 сотрудников.
- С максимальной зарплатой: Алексей Лебедев (90000).

### Вывод

Подзапрос в `WHERE` вычисляется один раз и возвращает скаляр (среднюю/максимальную зарплату).

---

## Task 13 — Скалярный подзапрос в SELECT

### SQL

```sql
SELECT
    e.EmployeeName,
    e.Salary,
    e.DepartmentId,
    ROUND(e.Salary - (SELECT AVG(e2.Salary) FROM Employees e2 WHERE e2.DepartmentId = e.DepartmentId), 2) AS DiffFromAvg
FROM Employees e
ORDER BY e.DepartmentId, e.EmployeeName;
```

### Результат

Для каждого сотрудника — разница между его зарплатой и средней по его отделу (округлено до 2 знаков).

### Вывод

Скалярный подзапрос в `SELECT` вычисляется для каждой строки и возвращает одно значение.

---

## Task 14 — EXISTS / NOT EXISTS

### SQL

```sql
-- с проектами
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);

-- без проектов
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
```

### Результат

Совпадает с результатами Task 08 (есть проекты) и Task 09 (нет проектов).

### Вывод

`EXISTS` проверяет наличие хотя бы одной строки в коррелированном подзапросе; `NOT EXISTS` — отсутствие.

---

## Task 15 — UNION / UNION ALL

### SQL

```sql
SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';

SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';
```

### Результат

- `UNION` — уникальные строки (меньше).
- `UNION ALL` — с дубликатами (больше строк).

### Вывод

`UNION` удаляет дубликаты, `UNION ALL` — нет; `UNION ALL` быстрее.

---

## Task 16 — UPDATE

### SQL

```sql
-- До
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = 1;

-- До/после для нанятых до 2022
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE HireDate < '2022-01-01';
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE HireDate < '2022-01-01';

-- HireDate одного сотрудника
UPDATE Employees SET HireDate = '2022-02-01' WHERE EmployeeId = 4;
```

### Результат

Зарплаты изменились только у целевых строк; `SELECT` до/после подтверждает.

### Вывод

`UPDATE ... WHERE` изменяет только подходящие строки. Без `WHERE` — все строки (осторожно).

---

## Task 17 — DELETE

### SQL

```sql
-- назначения с Hours = 0
SELECT * FROM EmployeeProjects WHERE Hours = 0;
DELETE FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) FROM EmployeeProjects;

-- удалить сотрудника (сначала дочерние)
SELECT * FROM Employees WHERE EmployeeId = 9;
DELETE FROM EmployeeProjects WHERE EmployeeId = 9;
DELETE FROM Employees WHERE EmployeeId = 9;
SELECT COUNT(*) FROM Employees;
```

### Результат

Удалены только целевые строки; внешние ключи не нарушены.

### Вывод

Перед удалением родительской строки удаляются дочерние (FK). `DELETE` без `WHERE` удаляет всё — использовать осторожно.

---

## Task 18 — Транзакция

### SQL

```sql
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary FROM Employees WHERE EmployeeId = 1;
ROLLBACK;
SELECT Salary FROM Employees WHERE EmployeeId = 1;  -- исходное

BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT;
SELECT Salary FROM Employees WHERE EmployeeId = 1;  -- изменённое
```

### Результат

После `ROLLBACK` значение исходное; после `COMMIT` — изменённое.

### Вывод

Транзакция позволяет откатить изменения (`ROLLBACK`) или зафиксировать (`COMMIT`).

---

## Task 19 — VIEW

### SQL

```sql
CREATE VIEW vw_EmployeeDetails AS
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId;
GO

SELECT * FROM vw_EmployeeDetails;

DROP VIEW vw_EmployeeDetails;
```

### Результат

Представление возвращает данные как обычный запрос; `DROP VIEW` выполняется без ошибок.

### Вывод

`VIEW` — сохранённый запрос; удобно переиспользовать; не хранит данные.

---

## Task 20 — Индексы

### SQL

```sql
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);

SET STATISTICS IO ON;

SELECT EmployeeName, Salary
FROM Employees
WHERE DepartmentId = 1 AND Salary > 50000;

SET STATISTICS IO OFF;
```

### Результат

Сравнение `logical reads` до/после показывает уменьшение при использовании индексов.

### Вывод

Индексы ускоряют поиск по колонкам `WHERE/JOIN`, но замедляют `INSERT/UPDATE`.

---

## Task 21 — Хранимые процедуры

### SQL

```sql
CREATE PROCEDURE sp_GetEmployeesByDepartment @DeptId INT
AS
BEGIN
    SELECT EmployeeId, EmployeeName, Salary
    FROM Employees
    WHERE DepartmentId = @DeptId;
END
GO

EXEC sp_GetEmployeesByDepartment @DeptId = 1;

CREATE PROCEDURE sp_GetAvgSalaryByDepartment
    @DeptId INT,
    @AvgSalary DECIMAL(10,2) OUTPUT
AS
BEGIN
    SELECT @AvgSalary = AVG(Salary)
    FROM Employees
    WHERE DepartmentId = @DeptId;
END
GO

DECLARE @avg DECIMAL(10,2);
EXEC sp_GetAvgSalaryByDepartment @DeptId = 1, @AvgSalary = @avg OUTPUT;
SELECT @avg AS AvgSalary;
```

### Результат

Обе процедуры вызываются и возвращают корректные результаты.

### Вывод

Процедуры инкапсулируют SQL; `OUTPUT`-параметр возвращает значение.

---

## Task 22 — Функции

### SQL

```sql
CREATE FUNCTION fn_GetAnnualSalary(@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN @MonthlySalary * 12;
END
GO

SELECT EmployeeName, Salary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary
FROM Employees;
GO

CREATE FUNCTION fn_GetEmployeesBySalaryRange(@Min DECIMAL(10,2), @Max DECIMAL(10,2))
RETURNS TABLE
AS
RETURN
(
    SELECT EmployeeId, EmployeeName, Salary
    FROM Employees
    WHERE Salary BETWEEN @Min AND @Max
);
GO

SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(40000, 60000);
```

### Результат

Скалярная функция работает в `SELECT`, табличная — в `FROM`.

### Вывод

Скалярная возвращает одно значение; табличная — таблицу (можно использовать в `FROM/JOIN`).

---

## Task 23 — Оконные функции

### SQL

```sql
SELECT
    EmployeeName,
    DepartmentId,
    Salary,
    ROW_NUMBER() OVER (ORDER BY Salary DESC) AS rn,
    RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS rnk,
    DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS drnk
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Результат

Ранги корректны; разница между `RANK` и `DENSE_RANK` видна при равных зарплатах.

### Вывод

`ROW_NUMBER` — уникальный номер; `RANK` — пропускает места при равенстве; `DENSE_RANK` — не пропускает.

---

## Task 24 — Оконные агрегаты

### SQL

```sql
SELECT
    EmployeeName,
    DepartmentId,
    Salary,
    SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptSum,
    AVG(Salary) OVER (PARTITION BY DepartmentId) AS DeptAvg,
    Salary - AVG(Salary) OVER (PARTITION BY DepartmentId) AS DiffFromAvg
FROM Employees
ORDER BY DepartmentId, Salary DESC;
```

### Результат

Оконные агрегаты совпадают с `GROUP BY`-результатами; отклонение корректно.

### Вывод

`OVER (PARTITION BY ...)` считает агрегат по группе, не сворачивая строки.

---

## Task 25 — CTE

### SQL

```sql
WITH AvgSalary AS (
    SELECT AVG(Salary) AS AvgSal FROM Employees
)
SELECT EmployeeName, Salary
FROM Employees, AvgSalary
WHERE Salary > AvgSal;

WITH DeptAvg AS (
    SELECT DepartmentId, AVG(Salary) AS AvgSal
    FROM Employees
    GROUP BY DepartmentId
)
SELECT TOP (3) d.DepartmentName, da.AvgSal
FROM DeptAvg da
INNER JOIN Departments d ON da.DepartmentId = d.DepartmentId
ORDER BY da.AvgSal DESC;
```

### Результат

CTE-версия возвращает тот же результат, что и подзапрос.

### Вывод

`WITH` делает запрос читаемее; CTE можно использовать многократно в одном запросе.

---

## Task 26 — CASE

### SQL

```sql
SELECT
    EmployeeName,
    Salary,
    CASE
        WHEN Salary > 60000 THEN 'High'
        WHEN Salary BETWEEN 40000 AND 60000 THEN 'Medium'
        ELSE 'Low'
    END AS SalaryLevel,
    HireDate,
    CASE
        WHEN HireDate < '2020-01-01' THEN 'Senior'
        WHEN HireDate BETWEEN '2020-01-01' AND '2022-12-31' THEN 'Mid'
        ELSE 'Junior'
    END AS Tenure
FROM Employees;
```

### Результат

Все категории назначены корректно, нет `NULL` без причины.

### Вывод

`CASE` — условная логика в `SELECT`; можно использовать для классификации.

---

## Task 27 — Даты

### SQL

```sql
SELECT
    EmployeeName,
    HireDate,
    DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsOfService,
    DATEDIFF(MONTH, HireDate, GETDATE()) AS MonthsOfService,
    DATEADD(YEAR, 1, HireDate) AS FirstAnniversary,
    FORMAT(HireDate, 'dd.MM.yyyy') AS HireDateFormatted
FROM Employees;
```

### Результат

Все вычисления корректны, формат даты соответствует шаблону.

### Вывод

`DATEDIFF` — разница в годах/месяцах; `DATEADD` — прибавить год; `FORMAT` — форматирование даты.

---

## Задания 28–30 (C# + SQL)

Код — в отдельном проекте `DatabaseApp`.  
Строка подключения — только через переменную окружения `PRACTICE_DB_CONNECTION`.