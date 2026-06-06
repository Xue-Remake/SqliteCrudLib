using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Abstraction
{
    public interface IDataAccessor
    {
        /// <summary>插入实体</summary>
        Task InsertAsync<T>(T entity, CancellationToken ct = default) where T : class, new();
        /// <summary>根据主键更新实体</summary>
        Task UpdateAsync<T>(T entity, CancellationToken ct = default) where T : class, new();
        /// <summary>根据主键删除实体</summary>
        Task DeleteAsync<T>(object keyValue, CancellationToken ct = default) where T : class, new();
        /// <summary>查询所有实体，可附带条件</summary>
        Task<List<T>> QueryAsync<T>(string? whereClause = null, object? parameters = null, CancellationToken ct = default) where T : class, new();
        // 非泛型字典操作
        Task InsertAsync(string tableName, IReadOnlyDictionary<string, object?> values, CancellationToken ct = default);
        Task UpdateAsync(string tableName, string keyColumn, object keyValue, IReadOnlyDictionary<string, object?> values, CancellationToken ct = default);
        Task DeleteAsync(string tableName, string keyColumn, object keyValue, CancellationToken ct = default);
        Task<IReadOnlyList<Dictionary<string, object?>>> QueryAsync(string tableName, IReadOnlyList<string>? columns = null, string? whereColumn = null, object? whereValue = null, CancellationToken ct = default);
    }
}
