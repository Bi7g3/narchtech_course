using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initial1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("30b5d792-140c-4cf5-826f-bd33c7043a59"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("ab11ef46-8382-4e41-9ec3-cfc8936edc14"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "KullaniciRolu", "Name", "PasswordHash", "PasswordSalt", "Status", "UpdatedDate", "UserName" },
                values: new object[] { new Guid("550be55e-0a98-435c-87bc-b2478b0c615d"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", null, null, new byte[] { 220, 249, 218, 195, 186, 93, 30, 224, 69, 165, 29, 52, 156, 235, 243, 79, 58, 50, 225, 23, 19, 227, 139, 137, 145, 131, 51, 57, 101, 93, 111, 137, 7, 255, 150, 81, 12, 57, 135, 24, 101, 132, 53, 79, 72, 94, 85, 51, 34, 14, 222, 144, 144, 107, 193, 133, 175, 161, 198, 130, 87, 249, 45, 152 }, new byte[] { 252, 189, 241, 97, 186, 150, 48, 61, 126, 9, 142, 2, 188, 247, 226, 198, 32, 90, 80, 195, 228, 97, 251, 75, 61, 172, 11, 161, 250, 11, 105, 145, 244, 47, 210, 184, 102, 61, 44, 114, 76, 214, 105, 185, 132, 248, 157, 229, 189, 22, 126, 171, 247, 217, 166, 242, 163, 6, 188, 110, 73, 46, 129, 122, 20, 26, 30, 174, 84, 230, 127, 210, 193, 180, 121, 26, 107, 16, 101, 155, 49, 255, 133, 116, 148, 25, 83, 90, 201, 249, 201, 162, 36, 170, 188, 179, 159, 11, 227, 206, 152, 131, 62, 17, 158, 155, 195, 139, 153, 162, 73, 188, 92, 178, 9, 185, 155, 86, 18, 105, 210, 134, 232, 155, 154, 166, 235, 156 }, true, null, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("d6b3a88b-0063-479b-979c-0ffae93d0df1"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("550be55e-0a98-435c-87bc-b2478b0c615d") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                values: new object[] { new Guid("ab11ef46-8382-4e41-9ec3-cfc8936edc14"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", null, null, new byte[] { 156, 24, 250, 207, 225, 213, 55, 189, 135, 21, 34, 148, 244, 46, 180, 29, 185, 150, 255, 102, 135, 147, 131, 98, 38, 139, 13, 227, 124, 217, 238, 200, 189, 111, 146, 101, 8, 183, 110, 10, 46, 4, 107, 2, 206, 252, 93, 62, 73, 139, 17, 36, 176, 10, 220, 226, 93, 217, 3, 67, 254, 202, 119, 225 }, new byte[] { 59, 56, 73, 39, 125, 112, 194, 195, 171, 238, 216, 210, 188, 232, 142, 20, 120, 223, 35, 209, 205, 169, 177, 227, 73, 192, 150, 177, 165, 132, 13, 88, 165, 62, 208, 126, 191, 83, 66, 217, 232, 183, 11, 55, 151, 58, 46, 41, 22, 161, 142, 214, 105, 107, 10, 112, 160, 172, 228, 205, 220, 63, 64, 24, 226, 167, 158, 181, 239, 1, 94, 113, 148, 119, 248, 181, 204, 192, 172, 19, 82, 91, 125, 105, 233, 228, 58, 176, 132, 109, 65, 33, 177, 232, 147, 135, 79, 253, 65, 96, 24, 93, 252, 17, 223, 108, 186, 26, 212, 121, 174, 221, 187, 218, 104, 81, 0, 146, 80, 39, 215, 26, 211, 230, 153, 244, 36, 82 }, true, null, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("30b5d792-140c-4cf5-826f-bd33c7043a59"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("ab11ef46-8382-4e41-9ec3-cfc8936edc14") });
        }
    }
}
