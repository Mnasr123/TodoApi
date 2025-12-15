using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using WebApplication2.Authentication;
using WebApplication2.Configration;
using WebApplication2.Configration.attachment;
using WebApplication2.Data;
using WebApplication2.Filter;
using WebApplication2.Middleware;
using WebApplication2.Sevices;
using Polly;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
var builder = WebApplication.CreateBuilder(args);
// لو عايز تعمل جيسون فايل له اولويه عن appsettings 
//builder.Configuration.AddJsonFile("");

// Add services to the container.


////////Configuration
///Configuration عشان استعمل اوبشن جوة الكنترولر لو معملتوش هستعمل  

builder.Services.Configure<Attachmentoption>(builder.Configuration.GetSection("Attachments"));

///عشان تخلى الlogger تظهر فى اوت بوت ويندوز

builder.Services.AddLogging(Clog =>
Clog.AddDebug()

    );

builder.Services.AddControllers(option =>
{
    //global filter لكل الاكشن
    option.Filters.Add<Logactivefilter>();
    //لكونترولر او ميسود filter لكل الاكشن
    option.Filters.Add<Senstivityfilter>();
    option.Filters.Add<PermissionBasic>();
});


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//builder.Services.AddScoped<IWeatherForecastService,WeatherForcescastService>();

/////conecetion DB
builder.Services.AddDbContext<ApplicationsDbcontext>(builders => builders.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]));

//builder.Services.AddDbContext<ApplicationDBContext>(options =>
//      options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

/////////////////////



///Basic Authentication
///
//builder.Services.AddAuthentication();
//.AddScheme<AuthenticationSchemeOptions, BasicAuthentication>("Basic", null);


///jwtBrear token

builder.Services.Configure<JwtPtions>(builder.Configuration.GetSection("Jwt"));
var Jwtq = builder.Configuration.GetSection("Jwt").Get<JwtPtions>();
builder.Services.AddSingleton<JwtPtions>();
 
builder.Services.AddAuthorization(options => {
    ///البولسى دة لازم يكون معها واحد من الرول دة على الاقل
    options.AddPolicy("SuperAdmin",builder=>
    {
        builder.RequireRole("Admin", "SuperUser");
        
        
        });

    // البولسيى دة لازم يكون معاها كلام دة
    options.AddPolicy("Employee", builder =>
    {
        builder.RequireClaim("Usertype","Employeesss");


    });

    //نوع تانىRequireAssertion
    options.AddPolicy("age", builder =>
    {
        builder.RequireAssertion(Context =>
        {
            var date= DateTime.Parse(Context.User.FindFirstValue("Dateofbirth")) ;

            return DateTime.Today.Year - date.Year>=25;
         });

    });

});

builder.Services.AddAuthentication()
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, option =>
    {
        //مهم لحفظ التوكن
        option.SaveToken = true;
        option.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Jwtq.Issuer,
            ValidateAudience = true,
            ValidAudience = Jwtq.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Jwtq.SigningKey))

        };

    });


/////////////////////


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.UseMiddleware<RateLimitationMiddleware>();
app.UseMiddleware<ProfilingMiddleware>();

app.MapControllers();
app.UseFileServer();
app.Run();
