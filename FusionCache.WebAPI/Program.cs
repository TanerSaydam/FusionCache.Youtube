using FusionCache.WebAPI.Context;
using Microsoft.EntityFrameworkCore;
using ZiggyCreatures.Caching.Fusion;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddRedisDistributedCache("redis");
builder.Services.AddDbContext<ApplicationDbContext>(opt =>
{
    opt.UseInMemoryDatabase("MyDb");
});
builder.Services.AddFusionCache()
    .WithDefaultEntryOptions(new FusionCacheEntryOptions()
    {
        Duration = TimeSpan.FromMinutes(30),
        IsFailSafeEnabled = true,
        FailSafeMaxDuration = TimeSpan.FromMinutes(60),
        FailSafeThrottleDuration = TimeSpan.FromSeconds(60),
        EagerRefreshThreshold = 0.9f
    })
    .WithSystemTextJsonSerializer()
    .WithRegisteredDistributedCache();

var app = builder.Build();

app.MapDefaultEndpoints();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (!dbContext.Products.Any())
    {
        var res = Product.SeedData();
        dbContext.AddRange(res);
        dbContext.SaveChanges();
    }
}

app.MapGet("/", async (
    ApplicationDbContext dbContext,
     IFusionCache cache,
    CancellationToken cancellationToken) =>
{
    var res = await cache.GetOrSetAsync(
        "products",
        async _ =>
        {
            return await dbContext.Products.ToListAsync(cancellationToken);
        });
    //opt =>
    //{
    //    opt.Duration = TimeSpan.FromMinutes(60);
    //});

    return res;
});

app.Run();
