using AutoMapper;
using GymmanagementBLL;
using GymmanagementDAL.Data.Context;
using GymmanagementDAL.Data.DataSeeding;
using GymmanagementDAL.Data.Reposotories.Classes;
using GymmanagementDAL.Data.Reposotories.InterFaces;
using GymManagmentBLL.ViewModels.AnalyticsViewModel;
using GymmanagementBLL.Service.Classes;
using GymmanagmentBLL.Service.Interfaces;
using Microsoft.EntityFrameworkCore;
using GymmanagementBLL.Service.Interfaces;
using GymmanagementBLL.Service.Interfaces.IAttachmentService;
using GymmanagementBLL.Service.Classes.AttachmentService;
using Microsoft.AspNetCore.Identity;
using GymmanagementDAL.Data.Entity;
using GymmanagementBLL.Service.Interfaces.IAccountService;
using GymmanagementBLL.Service.Classes.AccountService;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<GymDBContext>(option =>
{
    //option.UseSqlServer(builder.Configuration.GetSection("ConnectionString")["DefaultConnection"]);
    //option.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});
//builder.Services.AddScoped(typeof(IGenericRepository<>),typeof(GenericRepository<>));
//builder.Services.AddScoped<IPlanRposotory, PlanReposotry>();
builder.Services.AddScoped<IUnitOfWork, Uintofwork>();
builder.Services.AddScoped<ISessionRepository, SessionRepository>();
builder.Services.AddScoped<IMemberShipRepository, MemberShipRepository>();
builder.Services.AddScoped<IMemberSessionRepository, MemberSessionRepository>();
builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile())); 
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IAttachmentService, AttachmentService>();
builder.Services.AddScoped<IMemberShipService, MemberShipService>();
builder.Services.AddScoped<IMemberSessionService, MemberSessionService>();
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(config =>
{
    config.User.RequireUniqueEmail = true;
}).AddEntityFrameworkStores<GymDBContext>();
builder.Services.ConfigureApplicationCookie(option =>
{
    option.LoginPath = "/Account/Login";
    option.AccessDeniedPath = "/Account/AccessDenied";
});


var app = builder.Build();
#region DataSeed
using var scope = app.Services.CreateScope();
var dbcontext = scope.ServiceProvider.GetRequiredService<GymDBContext>();
//var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
//var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(); 
var pendingMigration = dbcontext.Database.GetPendingMigrations();
if (pendingMigration?.Any() ?? false)
{
    dbcontext.Database.Migrate();
}
GymDbContextSeeding.SeedData(dbcontext, app.Environment.ContentRootPath);
using (var scop = app.Services.CreateScope())
{
    var roleManager = scop.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scop.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    await IdentityDbContextSeeding.SeedDataAsync(roleManager, userManager);
}

#endregion

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();


app.Run();
