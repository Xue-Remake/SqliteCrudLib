using SqliteCrudLib.Abstraction;
using SqliteCrudLib.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Core
{
    internal class DataAccessor : IDataAccessor
    {
        private readonly SqliteDatabase _database;
        public DataAccessor(SqliteDatabase database) => _database = database;
        // ---------- 泛型操作 ----------
        public async Task InsertAsync<T>(T entity, CancellationToken ct = default) where T : class, new()
        {
            var meta = EntityMetaCache.Get<T>();
            var columns = meta.Columns;
            var colNames = columns.Select(c => c.ColumnName).ToList();
            var sql = SqlBuilder.BuildInsert(meta.TableName, colNames, out _);
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                for (int i = 0; i < columns.Count; i++)
                {
                    var value = columns[i].Property.GetValue(entity) ?? DBNull.Value;
                    cmd.Parameters.AddWithValue($"@p{i}", value);
                }
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task UpdateAsync<T>(T entity, CancellationToken ct = default) where T : class, new()
        {
            var meta = EntityMetaCache.Get<T>();
            if (meta.KeyColumn == null)
                throw new InvalidOperationException($"Entity {typeof(T).Name} does not define a key property.");
            var keyProp = meta.Columns.First(c => c.ColumnName == meta.KeyColumn);
            var setColumns = meta.Columns.Where(c => c.ColumnName != meta.KeyColumn).ToList();
            var setColNames = setColumns.Select(c => c.ColumnName).ToList();
            var sql = SqlBuilder.BuildUpdate(meta.TableName, setColNames, meta.KeyColumn, out _, out _);
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                for (int i = 0; i < setColumns.Count; i++)
                {
                    var value = setColumns[i].Property.GetValue(entity) ?? DBNull.Value;
                    cmd.Parameters.AddWithValue($"@s{i}", value);
                }
                cmd.Parameters.AddWithValue("@w0", keyProp.Property.GetValue(entity) ?? DBNull.Value);
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task DeleteAsync<T>(object keyValue, CancellationToken ct = default) where T : class, new()
        {
            var meta = EntityMetaCache.Get<T>();
            if (meta.KeyColumn == null)
                throw new InvalidOperationException($"Entity {typeof(T).Name} does not define a key property.");
            var sql = SqlBuilder.BuildDelete(meta.TableName, meta.KeyColumn, out _);
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@w0", keyValue);
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task<List<T>> QueryAsync<T>(string? whereClause = null, object? parameters = null, CancellationToken ct = default) where T : class, new()
        {
            var meta = EntityMetaCache.Get<T>();
            var columns = meta.Columns;
            var colNames = columns.Select(c => c.ColumnName).ToList();
            var sql = $"SELECT {string.Join(", ", colNames.Select(c => $"\"{c}\""))} FROM \"{meta.TableName}\"";
            if (!string.IsNullOrWhiteSpace(whereClause))
                sql += $" WHERE {whereClause}";
            return await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                if (parameters != null)
                {
                    foreach (var prop in parameters.GetType().GetProperties())
                        cmd.Parameters.AddWithValue($"@{prop.Name}", prop.GetValue(parameters) ?? DBNull.Value);
                }
                var results = new List<T>();
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    var obj = new T();
                    for (int i = 0; i < columns.Count; i++)
                    {
                        var colMeta = columns[i];
                        if (!reader.IsDBNull(i))
                        {
                            var value = reader.GetValue(i);
                            if (value.GetType() != colMeta.Property.PropertyType)
                                value = Convert.ChangeType(value, Nullable.GetUnderlyingType(colMeta.Property.PropertyType) ?? colMeta.Property.PropertyType);
                            colMeta.Property.SetValue(obj, value);
                        }
                    }
                    results.Add(obj);
                }
                return results;
            }, ct);
        }
        // ---------- 动态字典操作 ----------
        public async Task InsertAsync(string tableName, IReadOnlyDictionary<string, object?> values, CancellationToken ct = default)
        {
            var colNames = values.Keys.ToList();
            var sql = SqlBuilder.BuildInsert(tableName, colNames, out _);
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                for (int i = 0; i < colNames.Count; i++)
                    cmd.Parameters.AddWithValue($"@p{i}", values[colNames[i]] ?? DBNull.Value);
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task UpdateAsync(string tableName, string keyColumn, object keyValue, IReadOnlyDictionary<string, object?> values, CancellationToken ct = default)
        {
            var setColNames = values.Keys.ToList();
            var sql = SqlBuilder.BuildUpdate(tableName, setColNames, keyColumn, out _, out _);
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                for (int i = 0; i < setColNames.Count; i++)
                    cmd.Parameters.AddWithValue($"@s{i}", values[setColNames[i]] ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@w0", keyValue);
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task DeleteAsync(string tableName, string keyColumn, object keyValue, CancellationToken ct = default)
        {
            var sql = SqlBuilder.BuildDelete(tableName, keyColumn, out _);
            await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("@w0", keyValue);
                await cmd.ExecuteNonQueryAsync(ct);
                return true;
            }, ct);
        }
        public async Task<IReadOnlyList<Dictionary<string, object?>>> QueryAsync(string tableName, IReadOnlyList<string>? columns = null, string? whereColumn = null, object? whereValue = null, CancellationToken ct = default)
        {
            var selectedColumns = columns ?? new List<string>();
            var sql = SqlBuilder.BuildSelect(tableName, selectedColumns, whereColumn, out var whereParam);
            return await _database.ExecuteWithLockAsync(async connection =>
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                if (whereParam != null && whereColumn != null)
                    cmd.Parameters.AddWithValue(whereParam, whereValue ?? DBNull.Value);
                var rows = new List<Dictionary<string, object?>>();
                using var reader = await cmd.ExecuteReaderAsync(ct);
                while (await reader.ReadAsync(ct))
                {
                    var dict = new Dictionary<string, object?>();
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        dict[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }
                    rows.Add(dict);
                }
                return (IReadOnlyList<Dictionary<string, object?>>)rows;
            }, ct);
        }
    }
}
