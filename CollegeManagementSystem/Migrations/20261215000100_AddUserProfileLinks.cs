using CollegeManagementSystem.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CollegeManagementSystem.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261215000100_AddUserProfileLinks")]
    public partial class AddUserProfileLinks : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Teachers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Students_UserId",
                table: "Students",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_UserId",
                table: "Teachers",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Users_UserId",
                table: "Students",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_Users_UserId",
                table: "Teachers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            // Add missing role rows. Existing role IDs and accounts are preserved.
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Teacher')
    INSERT INTO Roles (RoleName) VALUES ('Teacher');
IF NOT EXISTS (SELECT 1 FROM Roles WHERE RoleName = 'Student')
    INSERT INTO Roles (RoleName) VALUES ('Student');
");

            // Backfill only exact, unique email matches with the expected role.
            // Ambiguous or unmatched profiles deliberately remain unlinked.
            migrationBuilder.Sql(@"
;WITH CandidateMatches AS
(
    SELECT s.StudentId, MIN(u.UserId) AS UserId
    FROM Students s
    INNER JOIN Users u ON LOWER(LTRIM(RTRIM(u.Email))) = LOWER(LTRIM(RTRIM(s.Email)))
    INNER JOIN Roles r ON r.RoleId = u.RoleId AND r.RoleName = 'Student'
    WHERE s.Email IS NOT NULL AND LTRIM(RTRIM(s.Email)) <> ''
    GROUP BY s.StudentId
    HAVING COUNT(*) = 1
)
UPDATE s SET UserId = c.UserId
FROM Students s INNER JOIN CandidateMatches c ON c.StudentId = s.StudentId;

;WITH CandidateMatches AS
(
    SELECT t.TeacherId, MIN(u.UserId) AS UserId
    FROM Teachers t
    INNER JOIN Users u ON LOWER(LTRIM(RTRIM(u.Email))) = LOWER(LTRIM(RTRIM(t.Email)))
    INNER JOIN Roles r ON r.RoleId = u.RoleId AND r.RoleName = 'Teacher'
    WHERE t.Email IS NOT NULL AND LTRIM(RTRIM(t.Email)) <> ''
    GROUP BY t.TeacherId
    HAVING COUNT(*) = 1
)
UPDATE t SET UserId = c.UserId
FROM Teachers t INNER JOIN CandidateMatches c ON c.TeacherId = t.TeacherId;
");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "FK_Students_Users_UserId", table: "Students");
            migrationBuilder.DropForeignKey(name: "FK_Teachers_Users_UserId", table: "Teachers");
            migrationBuilder.DropIndex(name: "IX_Students_UserId", table: "Students");
            migrationBuilder.DropIndex(name: "IX_Teachers_UserId", table: "Teachers");
            migrationBuilder.DropColumn(name: "UserId", table: "Students");
            migrationBuilder.DropColumn(name: "UserId", table: "Teachers");
            // Role rows are retained because users may have been assigned these roles.
        }
    }
}
