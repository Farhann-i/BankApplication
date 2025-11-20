using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BankApplication.Entity.Migrations
{
    /// <inheritdoc />
    public partial class FixCustomerApplicationQueryFilter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "b593ab23-944d-4d41-9fac-6be15da58b6b");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d94fcf11-5b25-4649-a31a-2f856ffb27de");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "9c1ae589-efad-4673-9c41-f01b9b40edc8", "c79d30f5-25e8-4bf3-99e3-10f7acd42f0b" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9c1ae589-efad-4673-9c41-f01b9b40edc8");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c79d30f5-25e8-4bf3-99e3-10f7acd42f0b");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2af421f0-f7e0-4e6b-9792-3190013e02a3", null, "Manager", "MANAGER" },
                    { "398e38f7-ae9d-495e-9a3b-2febc5efe24e", null, "Admin", "ADMIN" },
                    { "946c0a69-a233-4f6a-8a0e-b0a8959de293", null, "Customer", "CUSTOMER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AddedBy", "AddedOn", "Address", "City", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "IsActive", "IsDeleted", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "PinCode", "RemovedBy", "RemovedOn", "SecurityStamp", "State", "TwoFactorEnabled", "UpdatedBy", "UpdatedOn", "UserName" },
                values: new object[] { "b56b2cd1-7e3f-44f0-aa51-f27ca9ec3f13", 0, "System", new DateTime(2025, 11, 19, 14, 13, 4, 973, DateTimeKind.Local).AddTicks(1323), null, null, "0d2764a2-48c8-469f-9e2f-460bb0bdc548", "admin@kakanadbank.com", true, "System Administrator", true, false, false, null, "ADMIN@KAKANADBANK.COM", "ADMIN", "AQAAAAIAAYagAAAAEI4m72oMoFUzX20XuKvBBlbycfHZI4cQclzl2ECjRGcdMF5QzYzlPakO52Igs3UfBA==", null, false, null, null, null, "b7efb5e7-09d5-44ed-b95b-ffce4fce9901", null, false, null, null, "admin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "398e38f7-ae9d-495e-9a3b-2febc5efe24e", "b56b2cd1-7e3f-44f0-aa51-f27ca9ec3f13" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "2af421f0-f7e0-4e6b-9792-3190013e02a3");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "946c0a69-a233-4f6a-8a0e-b0a8959de293");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "398e38f7-ae9d-495e-9a3b-2febc5efe24e", "b56b2cd1-7e3f-44f0-aa51-f27ca9ec3f13" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "398e38f7-ae9d-495e-9a3b-2febc5efe24e");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "b56b2cd1-7e3f-44f0-aa51-f27ca9ec3f13");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "9c1ae589-efad-4673-9c41-f01b9b40edc8", null, "Admin", "ADMIN" },
                    { "b593ab23-944d-4d41-9fac-6be15da58b6b", null, "Manager", "MANAGER" },
                    { "d94fcf11-5b25-4649-a31a-2f856ffb27de", null, "Customer", "CUSTOMER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AddedBy", "AddedOn", "Address", "City", "ConcurrencyStamp", "Email", "EmailConfirmed", "FullName", "IsActive", "IsDeleted", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "PinCode", "RemovedBy", "RemovedOn", "SecurityStamp", "State", "TwoFactorEnabled", "UpdatedBy", "UpdatedOn", "UserName" },
                values: new object[] { "c79d30f5-25e8-4bf3-99e3-10f7acd42f0b", 0, "System", new DateTime(2025, 11, 19, 12, 54, 19, 245, DateTimeKind.Local).AddTicks(8514), null, null, "0f07c8a8-5bbd-49a4-b3da-3329301810f5", "admin@kakanadbank.com", true, "System Administrator", true, false, false, null, "ADMIN@KAKANADBANK.COM", "ADMIN", "AQAAAAIAAYagAAAAEJTOJOfuxWEDQiCJ7KPmrxqqoarIzd5Lu8dpUtq7yUelvzvrXk9bd2hzDWwMA37Igg==", null, false, null, null, null, "66e329c6-8717-4bfa-af37-9f8697f36a8e", null, false, null, null, "admin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "9c1ae589-efad-4673-9c41-f01b9b40edc8", "c79d30f5-25e8-4bf3-99e3-10f7acd42f0b" });
        }
    }
}
