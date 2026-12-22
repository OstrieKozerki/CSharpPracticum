using Microsoft.Data.SqlClient;

string? connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
if (string.IsNullOrWhiteSpace(connStr))
{
    Console.WriteLine("Переменная PRACTICE_DB_CONNECTION не задана.");
    return;
}

// Task 28: SELECT
try
{
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    await using var cmd = new SqlCommand("SELECT EmployeeName, Salary FROM Employees", conn);
    await using var reader = await cmd.ExecuteReaderAsync();
    Console.WriteLine("=== Task 28: Employees ===");
    while (await reader.ReadAsync())
        Console.WriteLine($"{reader.GetString(0)} — {reader.GetDecimal(1)}");
}
catch (SqlException ex)
{
    Console.WriteLine($"SQL ошибка: {ex.Message}");
}

// Task 29: параметризованный INSERT
async Task AddEmployee(string name, decimal salary, int deptId)
{
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    const string sql = @"INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
                         VALUES (@name, @salary, GETDATE(), @deptId)";
    await using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@name", name);
    cmd.Parameters.AddWithValue("@salary", salary);
    cmd.Parameters.AddWithValue("@deptId", deptId);
    await cmd.ExecuteNonQueryAsync();
}

await AddEmployee("Тестовый Сотрудник", 50000, 1);
Console.WriteLine("=== Task 29: добавлен сотрудник ===");

// Task 30: отчёт по отделам
{
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    string sql = @"
SELECT d.DepartmentName,
       COUNT(e.EmployeeId) AS EmpCount,
       AVG(e.Salary) AS AvgSalary
FROM Departments d
LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
GROUP BY d.DepartmentName
ORDER BY d.DepartmentName;";
    await using var cmd = new SqlCommand(sql, conn);
    await using var reader = await cmd.ExecuteReaderAsync();
    Console.WriteLine("=== Task 30: отчёт по отделам ===");
    Console.WriteLine($"{"Отдел",-20}{"Сотрудников",12}{"Средняя ЗП",15}");
    while (await reader.ReadAsync())
    {
        string dept = reader.GetString(0);
        int count = reader.GetInt32(1);
        decimal avg = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
        Console.WriteLine($"{dept,-20}{count,12}{avg,15:F2}");
    }
}
