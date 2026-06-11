using SqliteCrudLib.Core;

namespace Test
{
    internal class Program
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

            var newUser = new User
            {
                Id = 0,
                Name = "Alice",
                Age = 30,
                Email = "alice@example.com",
                CreatedAt = DateTime.UtcNow
            };
            await db.Data.UpdateAsync(newUser);

            List<User> allUsers = await db.Data.QueryAsync<User>();

            foreach (User usr in allUsers)
            {
                Console.WriteLine(usr.ToString());
            }

            Console.WriteLine();

            string whereClause = "\"Age\" > @MinAge";
            var parameters = new { MinAge = 25 };
            List<User> adults = await db.Data.QueryAsync<User>(whereClause, parameters);

            var user = (await db.Data.QueryAsync<User>("Id = @Id", new { Id = 0 })).First();
            user.Age = 31;
            user.Email = "alice_new@example.com";
            await db.Data.UpdateAsync(user);

            allUsers = await db.Data.QueryAsync<User>();

            foreach (User usr in allUsers)
            {
                Console.WriteLine(usr.ToString());
            }
        }
    }
}
