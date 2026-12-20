using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations
{
    public partial class NormalizeRolesAndStatuses : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Создаём справочник ролей.
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                });

            // 2. Создаём справочник статусов.
            migrationBuilder.CreateTable(
                name: "statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    code = table.Column<string>(
                        type: "character varying(20)",
                        maxLength: 20,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_statuses", x => x.id);
                });

            // 3. Заполняем справочники.
            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "code" },
                values: new object[,]
                {
                    { 1, "Диспетчер" },
                    { 2, "Механик" }
                });

            migrationBuilder.InsertData(
                table: "statuses",
                columns: new[] { "id", "code" },
                values: new object[,]
                {
                    { 1, "New" },
                    { 2, "InProgress" },
                    { 3, "Closed" },
                    { 4, "Cancelled" }
                });

            // 4. Добавляем временные nullable FK-столбцы.
            migrationBuilder.AddColumn<int>(
                name: "role_id",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "status_id",
                table: "downtime_requests",
                type: "integer",
                nullable: true);

            // 5. Переносим существующие значения в FK.
            migrationBuilder.Sql(
                """
                UPDATE users
                SET role_id = roles.id
                FROM roles
                WHERE users.role = roles.code;
                """);

            migrationBuilder.Sql(
                """
                UPDATE downtime_requests
                SET status_id = statuses.id
                FROM statuses
                WHERE downtime_requests.status = statuses.code;
                """);

            // 6. Проверяем, что все строки получили FK.
            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM users WHERE role_id IS NULL
                    ) THEN
                        RAISE EXCEPTION 'Не удалось сопоставить все роли пользователей';
                    END IF;

                    IF EXISTS (
                        SELECT 1 FROM downtime_requests WHERE status_id IS NULL
                    ) THEN
                        RAISE EXCEPTION 'Не удалось сопоставить все статусы заявок';
                    END IF;
                END $$;
                """);

            // 7. Делаем FK обязательными.
            migrationBuilder.AlterColumn<int>(
                name: "role_id",
                table: "users",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "status_id",
                table: "downtime_requests",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            // 8. Удаляем старые индекс и ограничение статуса.
            migrationBuilder.DropIndex(
                name: "IX_downtime_requests_status",
                table: "downtime_requests");

            migrationBuilder.DropCheckConstraint(
                name: "downtime_requests_status_check",
                table: "downtime_requests");

            // 9. Удаляем старые строковые столбцы.
            migrationBuilder.DropColumn(
                name: "role",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status",
                table: "downtime_requests");

            // 10. Создаём индексы и внешние ключи.
            migrationBuilder.CreateIndex(
                name: "IX_users_role_id",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "IX_downtime_requests_status_id",
                table: "downtime_requests",
                column: "status_id");

            migrationBuilder.CreateIndex(
                name: "IX_roles_code",
                table: "roles",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_statuses_code",
                table: "statuses",
                column: "code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_users_roles_role_id",
                table: "users",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_downtime_requests_statuses_status_id",
                table: "downtime_requests",
                column: "status_id",
                principalTable: "statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Возвращаем строковые столбцы.
            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "downtime_requests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            // Восстанавливаем значения из справочников.
            migrationBuilder.Sql(
                """
                UPDATE users
                SET role = roles.code
                FROM roles
                WHERE users.role_id = roles.id;
                """);

            migrationBuilder.Sql(
                """
                UPDATE downtime_requests
                SET status = statuses.code
                FROM statuses
                WHERE downtime_requests.status_id = statuses.id;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "downtime_requests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            // Удаляем внешние ключи и индексы.
            migrationBuilder.DropForeignKey(
                name: "FK_users_roles_role_id",
                table: "users");

            migrationBuilder.DropForeignKey(
                name: "FK_downtime_requests_statuses_status_id",
                table: "downtime_requests");

            migrationBuilder.DropIndex(
                name: "IX_users_role_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_downtime_requests_status_id",
                table: "downtime_requests");

            // Удаляем FK-столбцы и справочники.
            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "downtime_requests");

            migrationBuilder.DropTable(name: "roles");
            migrationBuilder.DropTable(name: "statuses");

            // Возвращаем прежний индекс и ограничение.
            migrationBuilder.CreateIndex(
                name: "IX_downtime_requests_status",
                table: "downtime_requests",
                column: "status");

            migrationBuilder.AddCheckConstraint(
                name: "downtime_requests_status_check",
                table: "downtime_requests",
                sql: "\"status\" IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        }
    }
}