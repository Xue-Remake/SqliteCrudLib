using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Infrastructure
{
    /// <summary>
    /// 帮助构建安全的参数化 SQL
    /// </summary>
    internal static class SqlBuilder
    {
        public static string BuildInsert(string tableName, IReadOnlyList<string> columns, out string parameterNames)
        {
            var cols = string.Join(", ", columns.Select(c => $"\"{c}\""));
            var paramList = string.Join(", ", columns.Select((_, i) => $"@p{i}"));
            parameterNames = paramList;
            return $"INSERT INTO \"{tableName}\" ({cols}) VALUES ({paramList})";
        }
        public static string BuildUpdate(string tableName, IReadOnlyList<string> setColumns, string whereColumn, out string setParamNames, out string whereParamName)
        {
            var setClause = string.Join(", ", setColumns.Select((c, i) => $"\"{c}\" = @s{i}"));
            setParamNames = string.Join(", ", setColumns.Select((_, i) => $"@s{i}"));
            whereParamName = "@w0";
            return $"UPDATE \"{tableName}\" SET {setClause} WHERE \"{whereColumn}\" = {whereParamName}";
        }
        public static string BuildDelete(string tableName, string whereColumn, out string whereParamName)
        {
            whereParamName = "@w0";
            return $"DELETE FROM \"{tableName}\" WHERE \"{whereColumn}\" = {whereParamName}";
        }
        public static string BuildSelect(string tableName, IReadOnlyList<string> columns, string? whereColumn, out string? whereParamName)
        {
            whereParamName = whereColumn != null ? "@w0" : null;
            var cols = columns.Count == 0 ? "*" : string.Join(", ", columns.Select(c => $"\"{c}\""));
            var sql = $"SELECT {cols} FROM \"{tableName}\"";
            if (whereColumn != null)
                sql += $" WHERE \"{whereColumn}\" = {whereParamName}";
            return sql;
        }
    }
}
