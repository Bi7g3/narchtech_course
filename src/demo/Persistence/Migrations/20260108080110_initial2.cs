using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initial2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("d6b3a88b-0063-479b-979c-0ffae93d0df1"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("550be55e-0a98-435c-87bc-b2478b0c615d"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "KullaniciRolu", "Name", "PasswordHash", "PasswordSalt", "Status", "UpdatedDate", "UserName" },
                values: new object[] { new Guid("f9563bc3-20aa-4740-becf-dac3702a3e9a"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", null, null, new byte[] { 131, 186, 237, 24, 90, 40, 93, 4, 188, 71, 185, 100, 78, 66, 169, 20, 171, 86, 3, 246, 140, 29, 104, 77, 72, 166, 253, 186, 249, 17, 17, 136, 195, 0, 195, 4, 84, 36, 77, 114, 77, 12, 116, 198, 151, 224, 185, 153, 113, 92, 74, 119, 30, 148, 61, 23, 206, 218, 156, 54, 33, 69, 175, 136 }, new byte[] { 98, 167, 56, 129, 8, 36, 108, 248, 154, 46, 143, 61, 176, 206, 100, 113, 57, 38, 4, 27, 220, 183, 174, 162, 227, 137, 222, 72, 82, 95, 94, 59, 12, 139, 34, 20, 234, 199, 105, 70, 63, 83, 46, 27, 222, 251, 120, 206, 218, 98, 162, 149, 82, 237, 145, 130, 52, 7, 9, 5, 191, 50, 241, 232, 93, 40, 35, 208, 98, 69, 8, 244, 199, 77, 226, 213, 7, 187, 93, 6, 171, 67, 217, 50, 78, 85, 184, 28, 231, 185, 102, 133, 128, 241, 107, 240, 149, 31, 173, 192, 248, 177, 127, 19, 60, 181, 172, 247, 253, 230, 229, 213, 202, 246, 74, 114, 149, 70, 183, 201, 241, 147, 175, 167, 171, 254, 68, 117 }, true, null, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("69af0f3b-b0c8-4d40-9d19-892568cff044"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("f9563bc3-20aa-4740-becf-dac3702a3e9a") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("69af0f3b-b0c8-4d40-9d19-892568cff044"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("f9563bc3-20aa-4740-becf-dac3702a3e9a"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "KullaniciRolu", "Name", "PasswordHash", "PasswordSalt", "Status", "UpdatedDate", "UserName" },
                values: new object[] { new Guid("550be55e-0a98-435c-87bc-b2478b0c615d"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", null, null, new byte[] { 220, 249, 218, 195, 186, 93, 30, 224, 69, 165, 29, 52, 156, 235, 243, 79, 58, 50, 225, 23, 19, 227, 139, 137, 145, 131, 51, 57, 101, 93, 111, 137, 7, 255, 150, 81, 12, 57, 135, 24, 101, 132, 53, 79, 72, 94, 85, 51, 34, 14, 222, 144, 144, 107, 193, 133, 175, 161, 198, 130, 87, 249, 45, 152 }, new byte[] { 252, 189, 241, 97, 186, 150, 48, 61, 126, 9, 142, 2, 188, 247, 226, 198, 32, 90, 80, 195, 228, 97, 251, 75, 61, 172, 11, 161, 250, 11, 105, 145, 244, 47, 210, 184, 102, 61, 44, 114, 76, 214, 105, 185, 132, 248, 157, 229, 189, 22, 126, 171, 247, 217, 166, 242, 163, 6, 188, 110, 73, 46, 129, 122, 20, 26, 30, 174, 84, 230, 127, 210, 193, 180, 121, 26, 107, 16, 101, 155, 49, 255, 133, 116, 148, 25, 83, 90, 201, 249, 201, 162, 36, 170, 188, 179, 159, 11, 227, 206, 152, 131, 62, 17, 158, 155, 195, 139, 153, 162, 73, 188, 92, 178, 9, 185, 155, 86, 18, 105, 210, 134, 232, 155, 154, 166, 235, 156 }, true, null, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("d6b3a88b-0063-479b-979c-0ffae93d0df1"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("550be55e-0a98-435c-87bc-b2478b0c615d") });
        }
    }
}
