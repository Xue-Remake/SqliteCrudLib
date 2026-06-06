using SqliteCrudLib.Abstraction;
using SqliteCrudLib.Models;
using Microsoft.Data.Sqlite;
using SqliteCrudLib.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Core
{
    internal class TableManager : ITableManager
    {
        private readonly SqliteDatabase _database; // 用于获取连接字符串和锁
        public TableManager(SqliteDatabase database) => _database = database;
        public async Task CreateTableAsync(string tableName, IReadOnlyList<TableColumnDefinition> columns, CancellationToken ct = default)
        {
            var colDefs = string.Join(", ", columns.Select(c =>
            {
                var def = $"\"{c.Name}\" {c.Type}";
                if (c.IsPrimaryKey) def += " PRIMARY KEY";
                if (c.AutoIncrement) def += " AUTOINCREMENT";
                if (c.NotNull) def += " NOT NULL";
                return def;
            }));
            var sql = $"CREATE TABLE IF NOT EXISTS \"{tableName}\" ({colDefs})";
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task DropTableAsync(string tableName, CancellationToken ct = default)
        {
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = $"DROP TABLE IF EXISTS \"{tableName}\"";
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task RenameTableAsync(string oldName, string newName, CancellationToken ct = default)
        {
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = $"ALTER TABLE \"{oldName}\" RENAME TO \"{newName}\"";
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task<bool> TableExistsAsync(string tableName, CancellationToken ct = default)
        {
            return await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name=@name";
                cmd.Parameters.AddWithValue("@name", tableName);
                var result = await cmd.ExecuteScalarAsync(ct);
                return result != null;
            }, ct);
        }
    }
}
