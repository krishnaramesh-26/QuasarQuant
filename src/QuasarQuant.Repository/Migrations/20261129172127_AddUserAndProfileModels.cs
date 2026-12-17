using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuasarQuant.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAndProfileModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "identity_users",
                columns: table => new
                {
                    uuid = table.Column<Guid>(type: "uuid", nullable: false),
                    username = table.Column<string>(type: "text", nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    email_address = table.Column<string>(type: "text", nullable: false),
                    email_confirmation_state = table.Column<bool>(type: "boolean", nullable: false),
                    account_lockout_state = table.Column<bool>(type: "boolean", nullable: false),
                    account_creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_account_update_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_identity_users", x => x.uuid);
                });

            migrationBuilder.CreateTable(
                name: "user_profiles",
                columns: table => new
                {
                    uuid = table.Column<Guid>(type: "uuid", nullable: false),
                    display_name = table.Column<string>(type: "text", nullable: false),
                    time_zone = table.Column<string>(type: "text", nullable: false),
                    preferred_currency = table.Column<string>(type: "text", nullable: false),
                    profile_creation_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_profile_update_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_profiles", x => x.uuid);
                    table.ForeignKey(
                        name: "fk_user_profiles_identity_users_uuid",
                        column: x => x.uuid,
                        principalTable: "identity_users",
                        principalColumn: "uuid",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_profiles");

            migrationBuilder.DropTable(
                name: "identity_users");
        }
    }
}
