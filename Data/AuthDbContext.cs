using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var readerRoleId = "28d65a5b-a7db-4850-b380-83591f7d7531";
            var writerRoleId = "9740f16c-24a1-4224-a7be-1bb00b7c6892";

            var roles = new List<IdentityRole>
            {
                new IdentityRole()
                {
                    Id = readerRoleId,
                    Name="Reader",
                    NormalizedName="Reader".ToUpper(),
                    ConcurrencyStamp=readerRoleId,
                },
                new IdentityRole()
                {
                 Id=writerRoleId,
                 Name="Writer",
                 NormalizedName="Writer".ToUpper(),
                 ConcurrencyStamp=writerRoleId,
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);

            // Create an Admin User
            var adminUserId = "edc267ec-d43c-4e3b-8108-a1a1f819906d";
            var admin = new IdentityUser()
            {
                Id = adminUserId,
                UserName = "admin@codepulse.com",
                Email = "admin@codepulse.com",
                NormalizedEmail = "ADMIN@CODEPULSE.COM",
                NormalizedUserName = "ADMIN@CODEPULSE.COM",
                PasswordHash = "AQAAAAIAAYagAAAAEFc+LA5nCipPNVILTLgRV6SDie4c7K+I6ZcXXHfc42DShrAUNAA/YUKtnPcO7ltRSA==",//Admin@123
                SecurityStamp = "STATIC_SECURITY_STAMP",
                ConcurrencyStamp = "STATIC_CONCURRENCY_STAMP"
            };

            admin.PasswordHash = "AQAAAAIAAYagAAAAEFc+LA5nCipPNVILTLgRV6SDie4c7K+I6ZcXXHfc42DShrAUNAA/YUKtnPcO7ltRSA==";

            builder.Entity<IdentityUser>().HasData(admin);

            // Give Roles To Admin

            var adminRoles = new List<IdentityUserRole<string>>()
            {
                new()
                {
                    UserId = adminUserId,
                    RoleId = readerRoleId
                },
                new()
                {
                    UserId = adminUserId,
                    RoleId = writerRoleId
                }
            };

            builder.Entity<IdentityUserRole<string>>().HasData(adminRoles);

        }
    }
}
