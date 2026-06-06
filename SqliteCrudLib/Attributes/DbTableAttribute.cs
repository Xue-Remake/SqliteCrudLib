using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Attributes
{
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public class DbTableAttribute : Attribute
    {
        public string Name { get; }
        public DbTableAttribute(string name) => Name = name;
    }
}
