using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Data.Migrations
{
    public partial class RenameIdentityTables : Migration
    {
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
                name: "FK_AspNetUsers_AspNetUsers_OwnerId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceReports_AspNetUsers_EmployeeId",
                table: "AttendanceReports");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_AspNetUsers_UserId",
                table: "Attendances");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveEntitlements_AspNetUsers_UserId",
                table: "LeaveEntitlements");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_AspNetUsers_UserId",
                table: "LeaveRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_AspNetUsers_UserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_ORDERS_AspNetUsers_EmployeeId",
                table: "ORDERS");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_AspNetRoles_RoleId",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_Tokens_AspNetUsers_UserId",
                table: "Tokens");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkCalendars_AspNetUsers_UserId",
                table: "WorkCalendars");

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
                newName: "EMPLOYEE_TOKENS");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "EMPLOYEES");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "EMPLOYEE_ROLES");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "EMPLOYEE_LOGINS");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "EMPLOYEE_CLAIMS");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "ROLES");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "ROLE_CLAIMS");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_OwnerId",
                table: "EMPLOYEES",
                newName: "IX_EMPLOYEES_OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "EMPLOYEE_ROLES",
                newName: "IX_EMPLOYEE_ROLES_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "EMPLOYEE_LOGINS",
                newName: "IX_EMPLOYEE_LOGINS_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "EMPLOYEE_CLAIMS",
                newName: "IX_EMPLOYEE_CLAIMS_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "ROLE_CLAIMS",
                newName: "IX_ROLE_CLAIMS_RoleId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EMPLOYEE_TOKENS",
                table: "EMPLOYEE_TOKENS",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EMPLOYEES",
                table: "EMPLOYEES",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EMPLOYEE_ROLES",
                table: "EMPLOYEE_ROLES",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EMPLOYEE_LOGINS",
                table: "EMPLOYEE_LOGINS",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_EMPLOYEE_CLAIMS",
                table: "EMPLOYEE_CLAIMS",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ROLES",
                table: "ROLES",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ROLE_CLAIMS",
                table: "ROLE_CLAIMS",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceReports_EMPLOYEES_EmployeeId",
                table: "AttendanceReports",
                column: "EmployeeId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_EMPLOYEES_UserId",
                table: "Attendances",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEE_CLAIMS_EMPLOYEES_UserId",
                table: "EMPLOYEE_CLAIMS",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEE_LOGINS_EMPLOYEES_UserId",
                table: "EMPLOYEE_LOGINS",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEE_ROLES_EMPLOYEES_UserId",
                table: "EMPLOYEE_ROLES",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEE_ROLES_ROLES_RoleId",
                table: "EMPLOYEE_ROLES",
                column: "RoleId",
                principalTable: "ROLES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEE_TOKENS_EMPLOYEES_UserId",
                table: "EMPLOYEE_TOKENS",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EMPLOYEES_EMPLOYEES_OwnerId",
                table: "EMPLOYEES",
                column: "OwnerId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveEntitlements_EMPLOYEES_UserId",
                table: "LeaveEntitlements",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_EMPLOYEES_UserId",
                table: "LeaveRequests",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_EMPLOYEES_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ORDERS_EMPLOYEES_EmployeeId",
                table: "ORDERS",
                column: "EmployeeId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ROLE_CLAIMS_ROLES_RoleId",
                table: "ROLE_CLAIMS",
                column: "RoleId",
                principalTable: "ROLES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_ROLES_RoleId",
                table: "RolePermissions",
                column: "RoleId",
                principalTable: "ROLES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tokens_EMPLOYEES_UserId",
                table: "Tokens",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkCalendars_EMPLOYEES_UserId",
                table: "WorkCalendars",
                column: "UserId",
                principalTable: "EMPLOYEES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttendanceReports_EMPLOYEES_EmployeeId",
                table: "AttendanceReports");

            migrationBuilder.DropForeignKey(
                name: "FK_Attendances_EMPLOYEES_UserId",
                table: "Attendances");

            migrationBuilder.DropForeignKey(
                name: "FK_EMPLOYEE_CLAIMS_EMPLOYEES_UserId",
                table: "EMPLOYEE_CLAIMS");

            migrationBuilder.DropForeignKey(
                name: "FK_EMPLOYEE_LOGINS_EMPLOYEES_UserId",
                table: "EMPLOYEE_LOGINS");

            migrationBuilder.DropForeignKey(
                name: "FK_EMPLOYEE_ROLES_EMPLOYEES_UserId",
                table: "EMPLOYEE_ROLES");

            migrationBuilder.DropForeignKey(
                name: "FK_EMPLOYEE_ROLES_ROLES_RoleId",
                table: "EMPLOYEE_ROLES");

            migrationBuilder.DropForeignKey(
                name: "FK_EMPLOYEE_TOKENS_EMPLOYEES_UserId",
                table: "EMPLOYEE_TOKENS");

            migrationBuilder.DropForeignKey(
                name: "FK_EMPLOYEES_EMPLOYEES_OwnerId",
                table: "EMPLOYEES");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveEntitlements_EMPLOYEES_UserId",
                table: "LeaveEntitlements");

            migrationBuilder.DropForeignKey(
                name: "FK_LeaveRequests_EMPLOYEES_UserId",
                table: "LeaveRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_EMPLOYEES_UserId",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_ORDERS_EMPLOYEES_EmployeeId",
                table: "ORDERS");

            migrationBuilder.DropForeignKey(
                name: "FK_ROLE_CLAIMS_ROLES_RoleId",
                table: "ROLE_CLAIMS");

            migrationBuilder.DropForeignKey(
                name: "FK_RolePermissions_ROLES_RoleId",
                table: "RolePermissions");

            migrationBuilder.DropForeignKey(
                name: "FK_Tokens_EMPLOYEES_UserId",
                table: "Tokens");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkCalendars_EMPLOYEES_UserId",
                table: "WorkCalendars");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ROLES",
                table: "ROLES");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ROLE_CLAIMS",
                table: "ROLE_CLAIMS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EMPLOYEES",
                table: "EMPLOYEES");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EMPLOYEE_TOKENS",
                table: "EMPLOYEE_TOKENS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EMPLOYEE_ROLES",
                table: "EMPLOYEE_ROLES");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EMPLOYEE_LOGINS",
                table: "EMPLOYEE_LOGINS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EMPLOYEE_CLAIMS",
                table: "EMPLOYEE_CLAIMS");

            migrationBuilder.RenameTable(
                name: "ROLES",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "ROLE_CLAIMS",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "EMPLOYEES",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "EMPLOYEE_TOKENS",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "EMPLOYEE_ROLES",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "EMPLOYEE_LOGINS",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "EMPLOYEE_CLAIMS",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameIndex(
                name: "IX_ROLE_CLAIMS_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_EMPLOYEES_OwnerId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_OwnerId");

            migrationBuilder.RenameIndex(
                name: "IX_EMPLOYEE_ROLES_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_EMPLOYEE_LOGINS_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_EMPLOYEE_CLAIMS_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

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
                name: "FK_AspNetUsers_AspNetUsers_OwnerId",
                table: "AspNetUsers",
                column: "OwnerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttendanceReports_AspNetUsers_EmployeeId",
                table: "AttendanceReports",
                column: "EmployeeId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendances_AspNetUsers_UserId",
                table: "Attendances",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveEntitlements_AspNetUsers_UserId",
                table: "LeaveEntitlements",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LeaveRequests_AspNetUsers_UserId",
                table: "LeaveRequests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_AspNetUsers_UserId",
                table: "Notifications",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ORDERS_AspNetUsers_EmployeeId",
                table: "ORDERS",
                column: "EmployeeId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RolePermissions_AspNetRoles_RoleId",
                table: "RolePermissions",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tokens_AspNetUsers_UserId",
                table: "Tokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkCalendars_AspNetUsers_UserId",
                table: "WorkCalendars",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
