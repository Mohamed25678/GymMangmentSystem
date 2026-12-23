using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.DataSeeding;
using GymMangmentSystemDemo_02.Entites.identity;
using GymMangmentSystemDemo_02.Extentions;
using GymMangmentSystemDemo_02.Profiles;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Repsitories;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.Services;
using GymMangmentSystemDemo_02.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<GymDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.Services.AddScoped<IPlanRepositoriy,PlanRepositories>();
builder.Services.AddScoped<IMembershipRepository,MembershipRepostiory>();
builder.Services.AddScoped<IPlanService,PlanService>(); 
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IMemberService, MemberService>();
//builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
builder.Services.AddScoped<ITranierService, TrainerService>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IMembersShipService, MemberShipService>();

builder.Services.AddScoped<IAnalyticalService, AnalyticalService>();
builder.Services.AddAutoMapper(mapper => mapper.AddProfile(new MappingProfile()));


builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Lockout.MaxFailedAccessAttempts = 6;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
})

    .AddEntityFrameworkStores<GymDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromHours(2);
});
builder.Services.AddScoped<IMailService, MailService>();
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));


    
var app = builder.Build();

await app.MigratieAndSeedAsync();
 
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();