using SqliteCrudLib.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Abstraction
{
    public interface ITableManager
    {
        /// <summary>创建表</summary>
        Task CreateTableAsync(string tableName, IReadOnlyList<TableColumnDefinition> columns, CancellationToken ct = default);
        /// <summary>删除表</summary>
        Task DropTableAsync(string tableName, CancellationToken ct = default);
        /// <summary>重命名表</summary>
        Task RenameTableAsync(string oldName, string newName, CancellationToken ct = default);
        /// <summary>检查表是否存在</summary>
        Task<bool> TableExistsAsync(string tableName, CancellationToken ct = default);
    }
}
