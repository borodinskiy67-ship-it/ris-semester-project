using backend.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261226000100_AddReferenceTablesAndLogin")]
public partial class AddReferenceTablesAndLogin : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS user_roles (
    code VARCHAR(30) PRIMARY KEY,
    name VARCHAR(80) NOT NULL
);
INSERT INTO user_roles(code, name) VALUES
 ('Принимающий', 'Принимающий'),
 ('Исполнитель', 'Исполнитель'),
 ('Guest', 'Гость');

CREATE TABLE IF NOT EXISTS ticket_statuses (
    code VARCHAR(30) PRIMARY KEY,
    name VARCHAR(80) NOT NULL
);
INSERT INTO ticket_statuses(code, name) VALUES
 ('New', 'Новая'),
 ('InProgress', 'В работе'),
 ('Closed', 'Закрыта'),
 ('Cancelled', 'Отменена');

ALTER TABLE users ADD COLUMN IF NOT EXISTS login VARCHAR(80);
UPDATE users SET login = email WHERE login IS NULL;
ALTER TABLE users ALTER COLUMN login SET NOT NULL;
CREATE UNIQUE INDEX users_login_key ON users(login);

ALTER TABLE users ALTER COLUMN password_hash TYPE VARCHAR(512);
ALTER TABLE users ALTER COLUMN password_hash DROP DEFAULT;
ALTER TABLE users DROP CONSTRAINT IF EXISTS users_role_fkey;
ALTER TABLE users ADD CONSTRAINT users_role_fkey
    FOREIGN KEY (role) REFERENCES user_roles(code) ON UPDATE CASCADE ON DELETE RESTRICT;

ALTER TABLE tickets DROP CONSTRAINT IF EXISTS tickets_status_check;
ALTER TABLE tickets ALTER COLUMN status TYPE VARCHAR(30);
ALTER TABLE tickets DROP CONSTRAINT IF EXISTS tickets_status_fkey;
ALTER TABLE tickets ADD CONSTRAINT tickets_status_fkey
    FOREIGN KEY (status) REFERENCES ticket_statuses(code) ON UPDATE CASCADE ON DELETE RESTRICT;
");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
ALTER TABLE tickets DROP CONSTRAINT IF EXISTS tickets_status_fkey;
ALTER TABLE tickets ALTER COLUMN status TYPE TEXT;
ALTER TABLE tickets ADD CONSTRAINT tickets_status_check
    CHECK (status IN ('New', 'InProgress', 'Closed', 'Cancelled'));
ALTER TABLE users DROP CONSTRAINT IF EXISTS users_role_fkey;
ALTER TABLE users ALTER COLUMN password_hash TYPE TEXT;
ALTER TABLE users ALTER COLUMN password_hash SET DEFAULT '';
DROP INDEX IF EXISTS users_login_key;
ALTER TABLE users DROP COLUMN IF EXISTS login;
DROP TABLE IF EXISTS ticket_statuses;
DROP TABLE IF EXISTS user_roles;
");
    }
}
