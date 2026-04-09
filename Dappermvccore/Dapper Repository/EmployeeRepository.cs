using Dapper;
using Dappermvccore.Models;
using System.Data;
using Microsoft.Data.SqlClient;
public class EmployeeRepository
{
    private readonly string _connectionString;

    public EmployeeRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("DefaultConnection");
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

    // Get All
    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        using var db = Connection;
        return await db.QueryAsync<Employee>(
            "sp_GetEmployees",
            commandType: CommandType.StoredProcedure);
    }

    // Get By Id
    public async Task<Employee> GetByIdAsync(int id)
    {
        using var db = Connection;
        return await db.QueryFirstOrDefaultAsync<Employee>(
            "sp_GetEmployeeById",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }

    // Insert
    public async Task AddAsync(Employee emp)
    {
        using var db = Connection;
        await db.ExecuteAsync(
            "sp_InsertEmployee",
            new { emp.Name, emp.Email, emp.Salary },
            commandType: CommandType.StoredProcedure);
    }

    // Update
    public async Task UpdateAsync(Employee emp)
    {
        using var db = Connection;
        await db.ExecuteAsync(
            "sp_UpdateEmployee",
            new { emp.Id, emp.Name, emp.Email, emp.Salary },
            commandType: CommandType.StoredProcedure);
    }

    // Delete
    public async Task DeleteAsync(int id)
    {
        using var db = Connection;
        await db.ExecuteAsync(
            "sp_DeleteEmployee",
            new { Id = id },
            commandType: CommandType.StoredProcedure);
    }
}