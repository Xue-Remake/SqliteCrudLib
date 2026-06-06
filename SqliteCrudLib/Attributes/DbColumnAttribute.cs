using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbColumnAttribute : Attribute
    {
        public string? Name { get; }
        public DbColumnAttribute() { }
        public DbColumnAttribute(string name) => Name = name;
    }
}
