namespace Pidu_proov.Migrations
{
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using Pidu_proov.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Pidu_proov.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Pidu_proov.Models.ApplicationDbContext";
        }

        protected override void Seed(Pidu_proov.Models.ApplicationDbContext context)
        {
            // Создаем менеджеры ролей и пользователей
            var roleStore = new RoleStore<IdentityRole>(context);
            var roleManager = new RoleManager<IdentityRole>(roleStore);
            var userStore = new UserStore<ApplicationUser>(context);
            var userManager = new UserManager<ApplicationUser>(userStore);

            // 1. Создаем роль Admin, если ее нет
            if (!context.Roles.Any(r => r.Name == "Admin")) 
            {
                var role = new IdentityRole { Name = "Admin" };
                roleManager.Create(role);
            }

            // 2. Создаем администратора
            var adminEmail = "martinrossakov@gmail.com";
            var adminUser = context.Users.FirstOrDefault(u => u.Email == adminEmail);

            if (adminUser == null)
            {
                var user = new ApplicationUser { UserName = adminEmail, Email = adminEmail };
                userManager.Create(user, "Rosmartin0688!"); // Твой безопасный пароль
                adminUser = user;
            }

            // 3. Добавляем пользователя в роль Admin
            if (!userManager.IsInRole(adminUser.Id, "Admin"))
            {
                userManager.AddToRole(adminUser.Id, "Admin");
            }
        }
    }
}
