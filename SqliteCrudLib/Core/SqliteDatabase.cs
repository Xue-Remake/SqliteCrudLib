using Microsoft.Data.Sqlite;
using SqliteCrudLib.Abstraction;
using SqliteCrudLib.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Core
{
    /// <summary>
    /// SQLite 数据库操作入口，线程安全，所有操作异步执行。
    /// </summary>
    public sealed class SqliteDatabase : IDisposable
    {
        private readonly AsyncLock _lock = new();
        private readonly TableManager _tableManager;
        private readonly DataAccessor _dataAccessor;
        public ITableManager Tables { get; }
        public IDataAccessor Data { get; }
        public string DatabasePath { get; }
        /// <param name="folderPath">数据库文件夹路径</param>
        /// <param name="databaseName">数据库文件名（含 .db 扩展名）</param>
        /// <param name="enableWal">是否启用 WAL 模式（推荐）</param>
        public SqliteDatabase(string folderPath, string databaseName = "data.db", bool enableWal = true)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Folder path cannot be empty.", nameof(folderPath));
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new ArgumentException("Database name cannot be empty.", nameof(databaseName));
            Directory.CreateDirectory(folderPath);
            DatabasePath = Path.Combine(folderPath, databaseName);
            ConnectionString = new SqliteConnectionStringBuilder
            {
                DataSource = DatabasePath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared,
                ForeignKeys = true
            }.ToString();
            // 初始化时确保 WAL 开启
            if (enableWal)
            {
                using var conn = new SqliteConnection(ConnectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "PRAGMA journal_mode=WAL;";
                cmd.ExecuteNonQuery();
            }
            _tableManager = new TableManager(this);
            _dataAccessor = new DataAccessor(this);
            Tables = _tableManager;
            Data = _dataAccessor;
        }
        internal string ConnectionString { get; }
        /// <summary>
        /// 内部使用的带锁执行器：获取锁 -> 创建连接 -> 执行操作 -> 释放连接和锁。
        /// </summary>
        internal async Task<T> ExecuteWithLockAsync<T>(Func<SqliteConnection, Task<T>> action, CancellationToken ct)
        {
            using (await _lock.LockAsync().ConfigureAwait(false))
            {
                await using var connection = new SqliteConnection(ConnectionString);
                await connection.OpenAsync(ct).ConfigureAwait(false);
                return await action(connection).ConfigureAwait(false);
            }
        }
        public void Dispose()
        {
            _lock?.Dispose();
        }

        // 添加到 SqliteDatabase.cs 中，放在 Dispose() 之前
        /// <summary>
        /// 确保为实体 T 对应的表已创建（若不存在则自动建表）。
        /// </summary>
        public Task EnsureTableAsync<T>(CancellationToken ct = default) where T : class, new()
            => EnsureTableAsync(typeof(T), ct);
        /// <summary>
        /// 确保为实体类型对应的表已创建（若不存在则自动建表）。
        /// </summary>
        public async Task EnsureTableAsync(Type entityType, CancellationToken ct = default)
        {
            var meta = EntityMetaCache.Get(entityType);
            var columns = EntityTableBuilder.BuildColumns(entityType);
            await Tables.CreateTableAsync(meta.TableName, columns, ct).ConfigureAwait(false);
        }
    }
}
