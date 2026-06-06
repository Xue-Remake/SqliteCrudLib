using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Infrastructure
{
    /// <summary>
    /// 将 C# 类型映射为 SQLite 类型名称。
    /// </summary>
    internal static class SqliteTypeMapper
    {
        public static string GetSqliteType(Type type)
        {
            if (type == typeof(int) || type == typeof(long) || type == typeof(short) || type == typeof(byte)) return "INTEGER";
            if (type == typeof(float) || type == typeof(double) || type == typeof(decimal)) return "REAL";
            if (type == typeof(bool)) return "INTEGER"; // SQLite 没有布尔，用 0/1
            if (type == typeof(string) || type == typeof(Guid)) return "TEXT";
            if (type == typeof(DateTime)) return "TEXT"; // ISO 8601
            if (type == typeof(byte[])) return "BLOB";
            return "TEXT";
        }
    }
}
