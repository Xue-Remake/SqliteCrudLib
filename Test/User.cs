using SqliteCrudLib.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    [DbTable("Users")]
    public class User
    {
        [DbKey]
        public int Id { get; set; }
        [DbColumn("UserName")]
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }

        public override string ToString()
        {
            return $"Id: {Id}" + Environment.NewLine + $"Name: {Name}" + Environment.NewLine + $"Age: {Age}" + Environment.NewLine + $"Email: {Email}";
        }
    }
}
