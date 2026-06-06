using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Exceptions
{
    public class TableNotFoundException : DatabaseException
    {
        public string TableName { get; }
        public TableNotFoundException(string tableName) : base($"Table '{tableName}' not found.")
        {
            TableName = tableName;
        }
    }
}
