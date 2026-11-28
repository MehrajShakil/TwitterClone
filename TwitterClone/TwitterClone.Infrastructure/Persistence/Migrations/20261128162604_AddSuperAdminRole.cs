using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSuperAdminRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[] { new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"), new DateTime(2026, 11, 28, 16, 26, 4, 426, DateTimeKind.Utc).AddTicks(9845), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "SuperAdmin" });


            // 1. Every existing user gets the "User" role (SeedData.UserRoleId).
            migrationBuilder.Sql("""
                    INSERT INTO "UserRoles" ("UserId", "RoleId", "Id", "AssignedAt", "CreatedAt", "CreatedBy")
                    SELECT u."Id", 'b6bbbcd6-0705-4373-bd09-d7df25cca2df', gen_random_uuid(), now(), now(), '00000000-0000-0000-0000-000000000000'
                    FROM "Users" u
                    WHERE NOT EXISTS (
                        SELECT 1 FROM "UserRoles" ur
                        WHERE ur."UserId" = u."Id" AND ur."RoleId" = 'b6bbbcd6-0705-4373-bd09-d7df25cca2df');
                    """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"));
        }
    }
}
