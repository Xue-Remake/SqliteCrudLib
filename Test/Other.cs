using SqliteCrudLib.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test
{
    internal class Other
    {
        static async Task Main(string[] args)
        {
            string dataFolder = Path.Combine(Directory.GetCurrentDirectory(), "data");
            var db = new SqliteDatabase(
                folderPath: dataFolder,
                databaseName: "myapp.db",
                enableWal: true
                );

            await db.EnsureTableAsync<User>();

            List<User> users = await db.Data.QueryAsync<User>();

            foreach (User usr in users)
            {
                Console.WriteLine(usr.ToString());
            }
        }
    }
}
