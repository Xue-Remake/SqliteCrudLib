using SqliteCrudLib.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Infrastructure
{
    internal static class EntityTableBuilder
    {
        /// <summary>
        /// 根据实体类型生成 TableColumnDefinition 列表，
        /// 仅处理简单类型，聚合类型会被忽略并记录警告。
        /// </summary>
        public static IReadOnlyList<TableColumnDefinition> BuildColumns(Type entityType)
        {
            var meta = EntityMetaCache.Get(entityType);
            var columns = new List<TableColumnDefinition>();
            foreach (var columnMeta in meta.Columns)
            {
                var propType = columnMeta.Property.PropertyType;
                // 跳过复杂类型（类、接口、结构体等，byte[] 和 string 除外）
                if (IsComplexType(propType))
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"[SqliteCrudLib] Property '{columnMeta.Property.Name}' of type '{propType.Name}' is complex and will be ignored.");
                    continue;
                }
                var sqlType = SqliteTypeMapper.GetSqliteType(propType);
                columns.Add(new TableColumnDefinition(
                    columnMeta.ColumnName,
                    sqlType,
                    isPromaryKey: columnMeta.IsKey,
                    autoIncrement: false,  // SQLite 的 INTEGER PRIMARY KEY 已隐含自增
                    notNull: false));
            }
            // 检查是否至少有一个主键
            if (columns.All(c => !c.IsPrimaryKey))
            {
                throw new InvalidOperationException(
                    $"Entity '{entityType.Name}' must have at least one property with [Key] attribute.");
            }
            return columns;
        }
        private static bool IsComplexType(Type type)
        {
            // 简单类型列表（可根据需要扩展）
            if (type.IsPrimitive || type.IsEnum) return false;
            if (type == typeof(string) || type == typeof(decimal) ||
                type == typeof(DateTime) || type == typeof(Guid) ||
                type == typeof(byte[])) return false;
            // Nullable<T> 的底层类型
            if (Nullable.GetUnderlyingType(type) != null)
                return IsComplexType(Nullable.GetUnderlyingType(type)!);
            // 其余视为复杂类型
            return true;
        }
    }
}
