using AuthSampleToken.Models;

namespace AuthSampleToken.Data
{
    public static class DbSeeder
    {
        public static void Seed(IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            db.Database.EnsureCreated();
            if (!db.Users.Any())
            {
                db.Users.Add(new User { Username = "admin", Password = BCrypt.Net.BCrypt.HashPassword("123456"), Role = "Admin" });
                db.Users.Add(new User { Username = "user1", Password = BCrypt.Net.BCrypt.HashPassword("123456"), Role = "User" });
                db.SaveChanges();
            }
        }
    }
}
