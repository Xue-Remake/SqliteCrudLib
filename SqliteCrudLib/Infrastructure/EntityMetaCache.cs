using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection;
using SqliteCrudLib.Attributes;
using System.Threading.Tasks;

namespace SqliteCrudLib.Infrastructure
{
    /// <summary>
    /// 反射缓存：储存实体的表名、列映射与主键信息
    /// </summary>
    internal static class EntityMetaCache
    {
        private static readonly ConcurrentDictionary<Type, EntityMeta> Cache = new();
        public static EntityMeta Get<T>() => Get(typeof(T));
        public static EntityMeta Get(Type type)
        {
            return Cache.GetOrAdd(type, _ =>
            {
                var tableAttr = type.GetCustomAttribute<DbTableAttribute>();
                var tableName = tableAttr?.Name ?? type.Name;
                var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead && p.CanWrite)
                    .ToList();
                var columns = new List<ColumnMeta>();
                string? keyColumn = null;
                foreach (var prop in props)
                {
                    var colAttr = prop.GetCustomAttribute<DbColumnAttribute>();
                    var colName = colAttr?.Name ?? prop.Name;
                    var isKey = Attribute.IsDefined(prop, typeof(DbKeyAttribute));
                    columns.Add(new ColumnMeta(prop, colName, isKey));
                    if (isKey) keyColumn = colName;
                }
                return new EntityMeta(tableName, columns, keyColumn);
            });
        }
    }
    internal class EntityMeta
    {
        public string TableName { get; }
        public IReadOnlyList<ColumnMeta> Columns { get; }
        public string? KeyColumn { get; }
        public EntityMeta(string tableName, IReadOnlyList<ColumnMeta> columns, string? keyColumn)
        {
            TableName = tableName;
            Columns = columns;
            KeyColumn = keyColumn;
        }
    }
    internal class ColumnMeta
    {
        public PropertyInfo Property { get; }
        public string ColumnName { get; }
        public bool IsKey { get; }
        public ColumnMeta(PropertyInfo property, string columnName, bool isKey)
        {
            Property = property;
            ColumnName = columnName;
            IsKey = isKey;
        }
    }
}
