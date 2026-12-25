using backend.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261224000200_AddAuthenticationFields")]
public partial class AddAuthenticationFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
ALTER TABLE users ADD COLUMN role VARCHAR(30) NOT NULL DEFAULT 'Исполнитель';
ALTER TABLE users ADD COLUMN password_hash TEXT NOT NULL DEFAULT '';
");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
ALTER TABLE users DROP COLUMN password_hash;
ALTER TABLE users DROP COLUMN role;
");
    }
}
