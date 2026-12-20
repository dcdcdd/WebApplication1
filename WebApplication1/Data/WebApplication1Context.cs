using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class WebApplication1Context(DbContextOptions<WebApplication1Context> options) : IdentityDbContext<WebApplication1.Data.ApplicationUser>(options)
{
}
