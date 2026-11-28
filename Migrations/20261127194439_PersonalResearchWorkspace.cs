using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace PersonalResearchAssistantV5.Migrations
{
    /// <inheritdoc />
    public partial class PersonalResearchWorkspace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Authors",
                table: "UserPdfs",
                type: "varchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Collection",
                table: "UserPdfs",
                type: "varchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Doi",
                table: "UserPdfs",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IndexIsPartial",
                table: "UserPdfs",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PageCount",
                table: "UserPdfs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PublicationYear",
                table: "UserPdfs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReadingStatus",
                table: "UserPdfs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Sha256",
                table: "UserPdfs",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "StorageBytes",
                table: "UserPdfs",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<bool>(
                name: "StoredInDatabase",
                table: "UserPdfs",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Tags",
                table: "UserPdfs",
                type: "varchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "UserPdfs",
                type: "varchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DataProtectionKeys",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    FriendlyName = table.Column<string>(type: "longtext", nullable: true),
                    Xml = table.Column<string>(type: "longtext", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataProtectionKeys", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PaperFiles",
                columns: table => new
                {
                    PaperId = table.Column<int>(type: "int", nullable: false),
                    Content = table.Column<byte[]>(type: "longblob", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaperFiles", x => x.PaperId);
                    table.ForeignKey(
                        name: "FK_PaperFiles_UserPdfs_PaperId",
                        column: x => x.PaperId,
                        principalTable: "UserPdfs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PaperPages",
                columns: table => new
                {
                    PaperId = table.Column<int>(type: "int", nullable: false),
                    Number = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "longtext", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaperPages", x => new { x.PaperId, x.Number });
                    table.ForeignKey(
                        name: "FK_PaperPages_UserPdfs_PaperId",
                        column: x => x.PaperId,
                        principalTable: "UserPdfs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ResearchNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    PaperId = table.Column<int>(type: "int", nullable: false),
                    Page = table.Column<int>(type: "int", nullable: true),
                    Text = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResearchNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResearchNotes_UserPdfs_PaperId",
                        column: x => x.PaperId,
                        principalTable: "UserPdfs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_UserPdfs_UserId_Sha256",
                table: "UserPdfs",
                columns: new[] { "UserId", "Sha256" },
                unique: true);

            migrationBuilder.DropIndex(
                name: "IX_UserPdfs_UserId",
                table: "UserPdfs");

            migrationBuilder.CreateIndex(
                name: "IX_ResearchNotes_PaperId",
                table: "ResearchNotes",
                column: "PaperId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataProtectionKeys");

            migrationBuilder.DropTable(
                name: "PaperFiles");

            migrationBuilder.DropTable(
                name: "PaperPages");

            migrationBuilder.DropTable(
                name: "ResearchNotes");

            migrationBuilder.CreateIndex(
                name: "IX_UserPdfs_UserId",
                table: "UserPdfs",
                column: "UserId");

            migrationBuilder.DropIndex(
                name: "IX_UserPdfs_UserId_Sha256",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "Authors",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "Collection",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "Doi",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "IndexIsPartial",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "PageCount",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "PublicationYear",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "ReadingStatus",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "Sha256",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "StorageBytes",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "StoredInDatabase",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "Tags",
                table: "UserPdfs");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "UserPdfs");
        }
    }
}
