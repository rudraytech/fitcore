using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitCore.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTablesName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_AspNetUsers_UserId",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "FitCoreUserTokens");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "FitCoreUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "FitCoreUserRoles");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "FitCoreUserLogins");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "FitCoreUserClaims");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "FitCoreRoles");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "FitCoreRoleClaims");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "FitCoreUserRoles",
                newName: "IX_FitCoreUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "FitCoreUserLogins",
                newName: "IX_FitCoreUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "FitCoreUserClaims",
                newName: "IX_FitCoreUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "FitCoreRoleClaims",
                newName: "IX_FitCoreRoleClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreUserTokens",
                table: "FitCoreUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreUsers",
                table: "FitCoreUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreUserRoles",
                table: "FitCoreUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreUserLogins",
                table: "FitCoreUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreUserClaims",
                table: "FitCoreUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreRoles",
                table: "FitCoreRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_FitCoreRoleClaims",
                table: "FitCoreRoleClaims",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FitCoreRoleClaims_FitCoreRoles_RoleId",
                table: "FitCoreRoleClaims",
                column: "RoleId",
                principalTable: "FitCoreRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FitCoreUserClaims_FitCoreUsers_UserId",
                table: "FitCoreUserClaims",
                column: "UserId",
                principalTable: "FitCoreUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FitCoreUserLogins_FitCoreUsers_UserId",
                table: "FitCoreUserLogins",
                column: "UserId",
                principalTable: "FitCoreUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FitCoreUserRoles_FitCoreRoles_RoleId",
                table: "FitCoreUserRoles",
                column: "RoleId",
                principalTable: "FitCoreRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FitCoreUserRoles_FitCoreUsers_UserId",
                table: "FitCoreUserRoles",
                column: "UserId",
                principalTable: "FitCoreUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FitCoreUserTokens_FitCoreUsers_UserId",
                table: "FitCoreUserTokens",
                column: "UserId",
                principalTable: "FitCoreUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_FitCoreUsers_UserId",
                table: "RefreshTokens",
                column: "UserId",
                principalTable: "FitCoreUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FitCoreRoleClaims_FitCoreRoles_RoleId",
                table: "FitCoreRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_FitCoreUserClaims_FitCoreUsers_UserId",
                table: "FitCoreUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_FitCoreUserLogins_FitCoreUsers_UserId",
                table: "FitCoreUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_FitCoreUserRoles_FitCoreRoles_RoleId",
                table: "FitCoreUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_FitCoreUserRoles_FitCoreUsers_UserId",
                table: "FitCoreUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_FitCoreUserTokens_FitCoreUsers_UserId",
                table: "FitCoreUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_RefreshTokens_FitCoreUsers_UserId",
                table: "RefreshTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreUserTokens",
                table: "FitCoreUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreUsers",
                table: "FitCoreUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreUserRoles",
                table: "FitCoreUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreUserLogins",
                table: "FitCoreUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreUserClaims",
                table: "FitCoreUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreRoles",
                table: "FitCoreRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_FitCoreRoleClaims",
                table: "FitCoreRoleClaims");

            migrationBuilder.RenameTable(
                name: "FitCoreUserTokens",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "FitCoreUsers",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "FitCoreUserRoles",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "FitCoreUserLogins",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "FitCoreUserClaims",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "FitCoreRoles",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "FitCoreRoleClaims",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameIndex(
                name: "IX_FitCoreUserRoles_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_FitCoreUserLogins_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_FitCoreUserClaims_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_FitCoreRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RefreshTokens_AspNetUsers_UserId",
                table: "RefreshTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
