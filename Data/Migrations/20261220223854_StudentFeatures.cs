using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazlaISPARTA.Data.Migrations
{
    /// <inheritdoc />
    public partial class StudentFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsStudentPrice",
                table: "Reservations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Reservations",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsStudentOnly",
                table: "Packages",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "StudentPerk",
                table: "Packages",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "StudentPrice",
                table: "Packages",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsStudentVerified",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "StudentEmail",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StudentVerifiedAt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            // Daha önce oluşturulmuş rezervasyonların tutarı, paketin indirimli fiyatıyla doldurulur.
            migrationBuilder.Sql(
                "UPDATE r SET r.Price = p.DiscountedPrice FROM Reservations r INNER JOIN Packages p ON p.Id = r.PackageId;");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_StudentEmail",
                table: "AspNetUsers",
                column: "StudentEmail",
                unique: true,
                filter: "[StudentEmail] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_StudentEmail",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsStudentPrice",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "IsStudentOnly",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "StudentPerk",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "StudentPrice",
                table: "Packages");

            migrationBuilder.DropColumn(
                name: "IsStudentVerified",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "StudentEmail",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "StudentVerifiedAt",
                table: "AspNetUsers");
        }
    }
}
