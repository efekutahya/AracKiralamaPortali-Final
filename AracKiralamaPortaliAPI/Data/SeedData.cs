using AracKiralamaPortaliAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AracKiralamaPortaliAPI.Data
{
    public static class SeedData
    {
        public static async Task SeedAsync(
            UserManager<AppUser>      userManager,
            RoleManager<IdentityRole> roleManager,
            AppDbContext               context)
        {
            // ── Roller ────────────────────────────────────────
            foreach (var role in new[] { "Admin", "User" })
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));

            // ── Admin Kullanıcı ───────────────────────────────
            const string adminEmail = "admin@rentacar.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new AppUser
                {
                    FirstName      = "Admin",
                    LastName       = "Yönetici",
                    Email          = adminEmail,
                    UserName       = adminEmail,
                    PhoneNumber    = "05001234567",
                    Address        = "İstanbul, Türkiye",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // ── Test Kullanıcı ────────────────────────────────
            const string userEmail = "user@rentacar.com";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new AppUser
                {
                    FirstName      = "Ahmet",
                    LastName       = "Yılmaz",
                    Email          = userEmail,
                    UserName       = userEmail,
                    PhoneNumber    = "05321234567",
                    Address        = "Ankara, Türkiye",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, "User123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "User");
            }

            // ── Kategoriler ───────────────────────────────────
            if (!await context.Categories.AnyAsync())
            {
                var categories = new[]
                {
                    new Category { Name = "Ekonomik",    Description = "Uygun fiyatlı, yakıt tasarruflu araçlar",   IconClass = "fa-car" },
                    new Category { Name = "Konfor",      Description = "Geniş ve konforlu sedan araçlar",           IconClass = "fa-car-side" },
                    new Category { Name = "SUV",         Description = "Geniş iç hacimli arazi araçları",           IconClass = "fa-truck-monster" },
                    new Category { Name = "Lüks",        Description = "Premium segment lüks araçlar",              IconClass = "fa-gem" },
                    new Category { Name = "Ticari",      Description = "İş amaçlı ticari araçlar ve minibüsler",   IconClass = "fa-shuttle-van" },
                    new Category { Name = "Elektrikli",  Description = "Çevre dostu elektrikli araçlar",            IconClass = "fa-bolt" }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();
            }

            // ── Lokasyonlar ───────────────────────────────────
            if (!await context.Locations.AnyAsync())
            {
                var locations = new[]
                {
                    new Location { Name = "İstanbul Havalimanı",       Address = "Arnavutköy, Tayakadın Mah.",            City = "İstanbul", Phone = "0212 463 30 00" },
                    new Location { Name = "Sabiha Gökçen Havalimanı",  Address = "Pendik, Sabiha Gökçen Havalimanı",      City = "İstanbul", Phone = "0216 588 88 88" },
                    new Location { Name = "Ankara Esenboğa Havalimanı",Address = "Akyurt, Esenboğa",                      City = "Ankara",   Phone = "0312 590 40 00" },
                    new Location { Name = "İzmir Adnan Menderes",      Address = "Gaziemir, Adnan Menderes Havalimanı",   City = "İzmir",    Phone = "0232 274 24 24" },
                    new Location { Name = "Antalya Havalimanı",        Address = "Muratpaşa, Antalya Havalimanı",         City = "Antalya",  Phone = "0242 444 74 23" },
                    new Location { Name = "İstanbul Kadıköy Şube",     Address = "Kadıköy, Bağdat Caddesi No:120",        City = "İstanbul", Phone = "0216 345 67 89" },
                    new Location { Name = "Ankara Kızılay Şube",       Address = "Çankaya, Atatürk Bulvarı No:55",        City = "Ankara",   Phone = "0312 425 67 89" },
                    new Location { Name = "Bursa Osmangazi Şube",      Address = "Osmangazi, Çekirge Cad. No:30",         City = "Bursa",    Phone = "0224 234 56 78" }
                };
                context.Locations.AddRange(locations);
                await context.SaveChangesAsync();
            }

            // ── Araçlar ───────────────────────────────────────
            if (!await context.Vehicles.AnyAsync())
            {
                var cats = await context.Categories.ToListAsync();
                int CatId(string name) => cats.First(c => c.Name == name).Id;

                var vehicles = new[]
                {
                    // Ekonomik
                    new Vehicle { Brand="Fiat",      Model="Egea",       Year=2026, PlateNumber="34 ABC 001", Color="Beyaz",   FuelType="Dizel",    TransmissionType="Manuel",   SeatCount=5, DailyPrice=850,   IsAvailable=true,  CategoryId=CatId("Ekonomik"),   ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/a/a4/2016_Fiat_Tipo_%28356%29_sedan_%2802-20%29.jpg/1200px-2016_Fiat_Tipo_%28356%29_sedan_%2802-20%29.jpg",      Description="Yakıt tasarruflu, şehir içi kullanıma uygun" },
                    new Vehicle { Brand="Renault",   Model="Clio",       Year=2026, PlateNumber="34 ABC 002", Color="Kırmızı", FuelType="Benzin",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=800,   IsAvailable=true,  CategoryId=CatId("Ekonomik"),   ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/7/7e/2019_Renault_Clio_Iconic_TCe_1.0_%281%29.jpg/1200px-2019_Renault_Clio_Iconic_TCe_1.0_%281%29.jpg",           Description="Kompakt ve çevik, şehir aracı" },
                    new Vehicle { Brand="Toyota",    Model="Yaris",      Year=2025, PlateNumber="06 DEF 003", Color="Gri",     FuelType="Hibrit",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=900,   IsAvailable=true,  CategoryId=CatId("Ekonomik"),   ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/e/e4/Toyota_Yaris_Hybrid_1.5_VVT-i_%28XP210%29.jpg/1200px-Toyota_Yaris_Hybrid_1.5_VVT-i_%28XP210%29.jpg",       Description="Hibrit motor, düşük yakıt tüketimi" },

                    // Konfor
                    new Vehicle { Brand="Volkswagen",Model="Passat",     Year=2026, PlateNumber="34 GHI 004", Color="Siyah",   FuelType="Dizel",    TransmissionType="Otomatik", SeatCount=5, DailyPrice=1500,  IsAvailable=true,  CategoryId=CatId("Konfor"),     ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/5/51/VW_Passat_B8_1.4_TSI_Highline.jpg/1200px-VW_Passat_B8_1.4_TSI_Highline.jpg",                                 Description="Geniş iç hacim, konforlu sürüş" },
                    new Vehicle { Brand="Toyota",    Model="Corolla",    Year=2026, PlateNumber="35 JKL 005", Color="Beyaz",   FuelType="Hibrit",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=1300,  IsAvailable=true,  CategoryId=CatId("Konfor"),     ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/f/f2/2019_Toyota_Corolla_Design_VVT-i_HEV_1.8.jpg/1200px-2019_Toyota_Corolla_Design_VVT-i_HEV_1.8.jpg",           Description="Güvenilir, ekonomik sedan" },
                    new Vehicle { Brand="Honda",     Model="Civic",      Year=2025, PlateNumber="06 MNO 006", Color="Lacivert",FuelType="Benzin",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=1400,  IsAvailable=true,  CategoryId=CatId("Konfor"),     ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/4/4f/Honda_Civic_e-HEV_%28XI%29_%E2%80%93_f_30092022.jpg/1200px-Honda_Civic_e-HEV_%28XI%29_%E2%80%93_f_30092022.jpg", Description="Sportif tasarım, dinamik sürüş" },

                    // SUV
                    new Vehicle { Brand="Nissan",    Model="Qashqai",    Year=2026, PlateNumber="34 PQR 007", Color="Gri",     FuelType="Benzin",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=1600,  IsAvailable=true,  CategoryId=CatId("SUV"),        ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/8/88/Nissan_Qashqai_e-Power_N-Connecta_%28J12%29_%E2%80%93_f_16072022.jpg/1200px-Nissan_Qashqai_e-Power_N-Connecta_%28J12%29_%E2%80%93_f_16072022.jpg", Description="Kompakt SUV, geniş bagaj" },
                    new Vehicle { Brand="Hyundai",   Model="Tucson",     Year=2026, PlateNumber="07 STU 008", Color="Beyaz",   FuelType="Dizel",    TransmissionType="Otomatik", SeatCount=5, DailyPrice=1800,  IsAvailable=true,  CategoryId=CatId("SUV"),        ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/5/55/Hyundai_Tucson_1.6_T-GDI_Hybrid_Prime_%28NX4%29_%E2%80%93_f_16042022.jpg/1200px-Hyundai_Tucson_1.6_T-GDI_Hybrid_Prime_%28NX4%29_%E2%80%93_f_16042022.jpg", Description="Modern tasarım, teknolojik donanım" },
                    new Vehicle { Brand="Toyota",    Model="RAV4",       Year=2025, PlateNumber="34 VWX 009", Color="Kırmızı", FuelType="Hibrit",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=2000,  IsAvailable=true,  CategoryId=CatId("SUV"),        ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/a/aa/2019_Toyota_RAV4_Design_2.5i.jpg/1200px-2019_Toyota_RAV4_Design_2.5i.jpg",                                   Description="4x4, her zeminde güvenli sürüş" },

                    // Lüks
                    new Vehicle { Brand="BMW",       Model="520i",       Year=2026, PlateNumber="34 LUX 010", Color="Siyah",   FuelType="Benzin",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=3500,  IsAvailable=true,  CategoryId=CatId("Lüks"),       ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/b/b5/2023_BMW_520i_M_Sport_%28G60%29_1.jpg/1200px-2023_BMW_520i_M_Sport_%28G60%29_1.jpg",                          Description="Premium sedan, üst düzey konfor" },
                    new Vehicle { Brand="Mercedes",  Model="C200",       Year=2026, PlateNumber="34 LUX 011", Color="Beyaz",   FuelType="Benzin",   TransmissionType="Otomatik", SeatCount=5, DailyPrice=3800,  IsAvailable=true,  CategoryId=CatId("Lüks"),       ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/6/62/Mercedes-Benz_W206_IMG_6053.jpg/1200px-Mercedes-Benz_W206_IMG_6053.jpg",                                     Description="Zarif tasarım, lüks sürüş deneyimi" },

                    // Ticari
                    new Vehicle { Brand="Ford",      Model="Transit Custom", Year=2025, PlateNumber="34 TIC 012", Color="Beyaz", FuelType="Dizel", TransmissionType="Manuel",   SeatCount=3, DailyPrice=1200, IsAvailable=true,  CategoryId=CatId("Ticari"),     ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/8/82/2018_Ford_Transit_Custom_300_Base_2.0.jpg/1200px-2018_Ford_Transit_Custom_300_Base_2.0.jpg",                   Description="Ticari taşıma için ideal" },
                    new Vehicle { Brand="Volkswagen",Model="Transporter",    Year=2026, PlateNumber="16 TIC 013", Color="Gri",   FuelType="Dizel", TransmissionType="Otomatik", SeatCount=9, DailyPrice=1800, IsAvailable=true,  CategoryId=CatId("Ticari"),     ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/c/cf/VW_Transporter_T6.1_Kasten.jpg/1200px-VW_Transporter_T6.1_Kasten.jpg",                                       Description="9 kişilik minibüs, grup seyahatleri için" },

                    // Elektrikli
                    new Vehicle { Brand="Tesla",     Model="Model 3",    Year=2026, PlateNumber="34 ELK 014", Color="Beyaz",   FuelType="Elektrik", TransmissionType="Otomatik", SeatCount=5, DailyPrice=2500,  IsAvailable=true,  CategoryId=CatId("Elektrikli"), ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/9/91/2019_Tesla_Model_3_Performance_AWD_Front.jpg/1200px-2019_Tesla_Model_3_Performance_AWD_Front.jpg",             Description="Sıfır emisyon, yüksek performans" },
                    new Vehicle { Brand="BYD",       Model="Atto 3",     Year=2026, PlateNumber="34 ELK 015", Color="Mavi",    FuelType="Elektrik", TransmissionType="Otomatik", SeatCount=5, DailyPrice=1800,  IsAvailable=true,  CategoryId=CatId("Elektrikli"), ImageUrl="https://upload.wikimedia.org/wikipedia/commons/thumb/2/2d/BYD_Atto_3_%E2%80%93_f_22102022.jpg/1200px-BYD_Atto_3_%E2%80%93_f_22102022.jpg",                               Description="Elektrikli SUV, geniş menzil" }
                };
                context.Vehicles.AddRange(vehicles);
                await context.SaveChangesAsync();
            }
        }
    }
}
