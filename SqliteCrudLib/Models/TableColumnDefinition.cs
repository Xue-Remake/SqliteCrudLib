using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Models
{
    /// <summary>
    /// 用于创建表时的列定义
    /// </summary>
    public class TableColumnDefinition
    {
        public string Name { get; }
        public string Type { get; }
        public bool IsPrimaryKey { get; }
        public bool AutoIncrement { get; }
        public bool NotNull { get; }
        public TableColumnDefinition(string name, string type, bool isPromaryKey, bool autoIncrement, bool notNull)
        {
            Name = name;
            Type = type;
            IsPrimaryKey = isPromaryKey;
            AutoIncrement = autoIncrement;
            NotNull = notNull;
        }
    }
}
