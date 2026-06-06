using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class DbKeyAttribute : Attribute
    {
        // 标记主键
    }
}
