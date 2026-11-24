using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class RefactorMemberToMembership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop old foreign keys to Members FIRST so we can update the ID values
            migrationBuilder.DropForeignKey(
                name: "FK_Loans_Members_MemberId",
                table: "Loans");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalRequests_Members_MemberId",
                table: "RentalRequests");

            // 2. Create the new Memberships table
            migrationBuilder.CreateTable(
                name: "Memberships",
                columns: table => new
                {
                    MembershipId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsPremiumMember = table.Column<bool>(type: "boolean", nullable: false),
                    MaxBorrowedBooks = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memberships", x => x.MembershipId);
                    table.ForeignKey(
                        name: "FK_Memberships_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Memberships_UserId",
                table: "Memberships",
                column: "UserId",
                unique: true);

            // 3. Migrate existing Member rows into Memberships
            migrationBuilder.Sql(@"
                INSERT INTO ""Memberships"" (""MembershipId"", ""UserId"", ""IsPremiumMember"", ""MaxBorrowedBooks"", ""CreatedAt"")
                SELECT ""MemberId"", ""UserId"", ""IsPremiumMember"", ""MaxBorrowedBooks"", NOW()
                FROM ""Members""
                ON CONFLICT (""MembershipId"") DO NOTHING;
            ");

            // 4. Update existing Loans and RentalRequests to point to AspNetUsers.Id (UserId) instead of MemberId
            migrationBuilder.Sql(@"
                UPDATE ""Loans"" l
                SET ""MemberId"" = m.""UserId""
                FROM ""Members"" m
                WHERE l.""MemberId"" = m.""MemberId"";
            ");

            migrationBuilder.Sql(@"
                UPDATE ""RentalRequests"" r
                SET ""MemberId"" = m.""UserId""
                FROM ""Members"" m
                WHERE r.""MemberId"" = m.""MemberId"";
            ");

            // 5. Drop old Members table
            migrationBuilder.DropTable(
                name: "Members");

            // 6. Rename column MemberId -> UserId in Loans and RentalRequests
            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "RentalRequests",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_RentalRequests_MemberId",
                table: "RentalRequests",
                newName: "IX_RentalRequests_UserId");

            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "Loans",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Loans_MemberId",
                table: "Loans",
                newName: "IX_Loans_UserId");

            // 7. Add new foreign keys pointing to AspNetUsers.Id
            migrationBuilder.AddForeignKey(
                name: "FK_Loans_AspNetUsers_UserId",
                table: "Loans",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRequests_AspNetUsers_UserId",
                table: "RentalRequests",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Loans_AspNetUsers_UserId",
                table: "Loans");

            migrationBuilder.DropForeignKey(
                name: "FK_RentalRequests_AspNetUsers_UserId",
                table: "RentalRequests");

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    MemberId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsPremiumMember = table.Column<bool>(type: "boolean", nullable: false),
                    MaxBorrowedBooks = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.MemberId);
                    table.ForeignKey(
                        name: "FK_Members_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Members_UserId",
                table: "Members",
                column: "UserId",
                unique: true);

            migrationBuilder.Sql(@"
                INSERT INTO ""Members"" (""MemberId"", ""UserId"", ""IsPremiumMember"", ""MaxBorrowedBooks"")
                SELECT ""MembershipId"", ""UserId"", ""IsPremiumMember"", ""MaxBorrowedBooks""
                FROM ""Memberships"";
            ");

            migrationBuilder.DropTable(
                name: "Memberships");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "RentalRequests",
                newName: "MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_RentalRequests_UserId",
                table: "RentalRequests",
                newName: "IX_RentalRequests_MemberId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Loans",
                newName: "MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Loans_UserId",
                table: "Loans",
                newName: "IX_Loans_MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Loans_Members_MemberId",
                table: "Loans",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RentalRequests_Members_MemberId",
                table: "RentalRequests",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "MemberId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
