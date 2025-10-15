namespace _225051876_MIDTERN.Migrations
{
    using _225051876_MIDTERN.Models;
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<_225051876_MIDTERN.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(_225051876_MIDTERN.Models.ApplicationDbContext context)
        {
            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
        {
            new Category { Name = "Món Khai Vị" },
            new Category { Name = "Món Chính" },
            new Category { Name = "Món Tráng Miệng" },
            new Category { Name = "Đồ Uống" }
        };
                categories.ForEach(c => context.Categories.AddOrUpdate(p => p.Name, c));
                context.SaveChanges();
            }

            // Seed Recipes
            if (!context.Recipes.Any())
            {
                var recipes = new List<Recipe>
                {
                    new Recipe
                    {
                        Title = "Phở Bò",
                        Description = "Món phở truyền thống Việt Nam với nước dùng đậm đà",
                        TimeNeeded = "2 giờ",
                        Ingredients = "Bánh phở 500g, thịt bò 300g, xương bò 1kg, hành tây 2 củ, gừng 1 củ, quế, hồi, thảo quả",
                        Steps = "1. Nấu nước dùng từ xương bò\n2. Luộc bánh phở\n3. Thái thịt bò mỏng\n4. Trang trí với rau thơm",
                        ImageUrl = "/Content/images/recepie/recpie_1.png",
                        CategoryId = 2
                    },
                    new Recipe
                    {
                        Title = "Bún Bò Huế",
                        Description = "Món bún đặc sản xứ Huế với vị cay nồng",
                        TimeNeeded = "3 giờ",
                        Ingredients = "Bún 500g, thịt bò 400g, chả cua 200g, sả, ớt, tỏi, mắm ruốc",
                        Steps = "1. Nấu nước dùng với sả và ớt\n2. Luộc thịt bò\n3. Chuẩn bị chả cua\n4. Trang trí và thưởng thức",
                        ImageUrl = "/Content/images/recepie/recpie_2.png",
                        CategoryId = 2
                    },
                    new Recipe
                    {
                        Title = "Gỏi Cuốn Tôm Thịt",
                        Description = "Món gỏi cuốn tươi mát với tôm và thịt",
                        TimeNeeded = "30 phút",
                        Ingredients = "Bánh tráng 20 tờ, tôm 200g, thịt ba chỉ 200g, rau xà lách, rau thơm, bún",
                        Steps = "1. Luộc tôm và thịt\n2. Chuẩn bị rau sống\n3. Cuốn bánh tráng\n4. Chấm với nước mắm pha",
                        ImageUrl = "/Content/images/recepie/recpie_3.png",
                        CategoryId = 1
                    },
                    new Recipe
                    {
                        Title = "Chả Cá Lã Vọng",
                        Description = "Món chả cá Hà Nội nổi tiếng",
                        TimeNeeded = "1 giờ",
                        Ingredients = "Cá lăng 500g, nghệ, sả, tỏi, dầu ăn, bún, rau thơm",
                        Steps = "1. Ướp cá với nghệ và gia vị\n2. Chiên cá vàng\n3. Chuẩn bị bún và rau\n4. Thưởng thức với nước mắm",
                        ImageUrl = "/Content/images/recepie/recpie_4.png",
                        CategoryId = 2
                    },
                    new Recipe
                    {
                        Title = "Bánh Xèo",
                        Description = "Bánh xèo giòn rụm với nhân tôm thịt",
                        TimeNeeded = "45 phút",
                        Ingredients = "Bột gạo 300g, nước cốt dừa 200ml, tôm 200g, thịt ba chỉ 200g, giá đỗ, rau xà lách",
                        Steps = "1. Pha bột bánh xèo\n2. Chuẩn bị nhân tôm thịt\n3. Đổ bánh xèo\n4. Cuốn với rau sống",
                        ImageUrl = "/Content/images/recepie/recpie_5.png",
                        CategoryId = 1
                    },
                    new Recipe
                    {
                        Title = "Cơm Tấm Sài Gòn",
                        Description = "Món cơm tấm đặc sản miền Nam",
                        TimeNeeded = "1 giờ",
                        Ingredients = "Gạo tấm 500g, sườn nướng 400g, chả trứng 200g, bì, đồ chua",
                        Steps = "1. Nấu cơm tấm\n2. Nướng sườn\n3. Chuẩn bị chả trứng\n4. Trang trí và thưởng thức",
                        ImageUrl = "/Content/images/recepie/recpie_6.png",
                        CategoryId = 2
                    },
                    new Recipe
                    {
                        Title = "Chè Ba Màu",
                        Description = "Món chè đậu đỏ, đậu xanh và bánh lọt",
                        TimeNeeded = "1 giờ",
                        Ingredients = "Đậu đỏ 200g, đậu xanh 200g, bánh lọt 200g, nước cốt dừa, đường",
                        Steps = "1. Nấu đậu đỏ và đậu xanh\n2. Làm bánh lọt\n3. Pha nước cốt dừa\n4. Xếp chè và thưởng thức",
                        ImageUrl = "/Content/images/recepie/recpie_1.png",
                        CategoryId = 3
                    },
                    new Recipe
                    {
                        Title = "Bánh Flan",
                        Description = "Món bánh flan mềm mịn với caramel",
                        TimeNeeded = "1 giờ 30 phút",
                        Ingredients = "Trứng gà 6 quả, sữa tươi 500ml, đường 200g, vani",
                        Steps = "1. Làm caramel\n2. Pha hỗn hợp trứng sữa\n3. Hấp bánh flan\n4. Để nguội và thưởng thức",
                        ImageUrl = "/Content/images/recepie/recpie_2.png",
                        CategoryId = 3
                    },
                    new Recipe
                    {
                        Title = "Nước Dừa Tươi",
                        Description = "Nước dừa tươi mát lạnh giải nhiệt",
                        TimeNeeded = "5 phút",
                        Ingredients = "Dừa tươi 2 quả, đá viên, đường (tùy chọn)",
                        Steps = "1. Chặt dừa lấy nước\n2. Thêm đá viên\n3. Có thể thêm đường\n4. Thưởng thức ngay",
                        ImageUrl = "/Content/images/recepie/recpie_3.png",
                        CategoryId = 4
                    },
                    new Recipe
                    {
                        Title = "Trà Đá",
                        Description = "Trà đá truyền thống Việt Nam",
                        TimeNeeded = "15 phút",
                        Ingredients = "Trà xanh 50g, nước sôi 1 lít, đá viên, đường",
                        Steps = "1. Pha trà với nước sôi\n2. Để nguội\n3. Thêm đá viên\n4. Thêm đường tùy khẩu vị",
                        ImageUrl = "/Content/images/recepie/recpie_4.png",
                        CategoryId = 4
                    },
                    new Recipe
                    {
                        Title = "Bún Chả Hà Nội",
                        Description = "Món bún chả đặc sản Hà Nội với thịt nướng thơm ngon",
                        TimeNeeded = "1.5 giờ",
                        Ingredients = "Bún 500g, thịt ba chỉ 400g, thịt nạc 200g, nước mắm, đường, tỏi, ớt",
                        Steps = "1. Ướp thịt với gia vị\n2. Nướng thịt trên than hoa\n3. Pha nước chấm\n4. Chuẩn bị bún và rau sống",
                        ImageUrl = "/Content/images/recepie/recpie_5.png",
                        CategoryId = 2
                    },
                    new Recipe
                    {
                        Title = "Nem Nướng Nha Trang",
                        Description = "Nem nướng đặc sản Nha Trang với vị ngọt đậm đà",
                        TimeNeeded = "2 giờ",
                        Ingredients = "Thịt heo 500g, bì heo 100g, bánh tráng, rau sống, nước mắm pha",
                        Steps = "1. Xay thịt và bì heo\n2. Nướng nem trên than\n3. Chuẩn bị bánh tráng và rau\n4. Cuốn và chấm nước mắm",
                        ImageUrl = "/Content/images/recepie/recpie_6.png",
                        CategoryId = 1
                    },
                    new Recipe
                    {
                        Title = "Chè Đậu Đỏ",
                        Description = "Chè đậu đỏ ngọt ngào, bổ dưỡng",
                        TimeNeeded = "1 giờ",
                        Ingredients = "Đậu đỏ 200g, đường cát 100g, nước cốt dừa, đá viên",
                        Steps = "1. Ngâm đậu đỏ qua đêm\n2. Nấu đậu đỏ mềm\n3. Thêm đường\n4. Thêm nước cốt dừa và đá",
                        ImageUrl = "/Content/images/recepie/recpie_1.png",
                        CategoryId = 3
                    },
                    new Recipe
                    {
                        Title = "Cà Phê Sữa Đá",
                        Description = "Cà phê sữa đá truyền thống Việt Nam",
                        TimeNeeded = "10 phút",
                        Ingredients = "Cà phê phin 20g, sữa đặc 30ml, đá viên, nước sôi",
                        Steps = "1. Pha cà phê bằng phin\n2. Thêm sữa đặc\n3. Khuấy đều\n4. Thêm đá viên",
                        ImageUrl = "/Content/images/recepie/recpie_2.png",
                        CategoryId = 4
                    }
                };
                recipes.ForEach(r => context.Recipes.AddOrUpdate(p => p.Title, r));
                context.SaveChanges();
            }

            // Seed Admin User
            if (!context.Users.Any(u => u.UserName == "admin@example.com"))
            {
                var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(context));
                var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));

                // Tạo role Admin
                if (!roleManager.RoleExists("Admin"))
                {
                    roleManager.Create(new IdentityRole("Admin"));
                }

                // Tạo user Admin
                var adminUser = new ApplicationUser
                {
                    UserName = "admin@example.com",
                    Email = "admin@example.com"
                };

                var result = userManager.Create(adminUser, "Admin123!");
                if (result.Succeeded)
                {
                    userManager.AddToRole(adminUser.Id, "Admin");
                }
            }
        }
       
    }
}
