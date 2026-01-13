using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class initial3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                values: new object[] { new Guid("09269ab2-6586-481f-bbd1-35de0b22f7fe"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", null, null, new byte[] { 224, 131, 25, 98, 124, 114, 249, 42, 198, 128, 102, 226, 85, 72, 189, 227, 65, 223, 89, 124, 98, 200, 26, 86, 165, 23, 58, 235, 241, 66, 156, 30, 173, 80, 197, 121, 219, 183, 181, 135, 5, 44, 31, 54, 37, 233, 210, 132, 32, 44, 245, 244, 37, 246, 120, 110, 80, 253, 210, 79, 113, 107, 53, 162 }, new byte[] { 176, 182, 157, 200, 198, 250, 253, 115, 251, 201, 140, 253, 133, 217, 67, 1, 113, 35, 190, 28, 237, 212, 82, 101, 162, 174, 175, 131, 193, 222, 139, 52, 123, 177, 158, 207, 1, 212, 105, 141, 117, 205, 40, 192, 91, 213, 122, 210, 55, 24, 185, 138, 160, 167, 226, 2, 43, 8, 43, 242, 149, 141, 76, 245, 134, 99, 162, 188, 183, 0, 163, 38, 114, 254, 4, 60, 43, 10, 232, 216, 1, 113, 157, 48, 75, 248, 232, 97, 124, 75, 214, 127, 30, 63, 135, 22, 101, 107, 145, 215, 71, 157, 123, 205, 101, 1, 131, 248, 122, 210, 23, 251, 210, 130, 44, 52, 142, 139, 200, 63, 79, 93, 23, 244, 78, 226, 79, 74 }, true, null, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("8b93c237-c06f-490b-9cd4-518dece452cc"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("09269ab2-6586-481f-bbd1-35de0b22f7fe") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserOperationClaims",
                keyColumn: "Id",
                keyValue: new Guid("8b93c237-c06f-490b-9cd4-518dece452cc"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("09269ab2-6586-481f-bbd1-35de0b22f7fe"));

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "AuthenticatorType", "CreatedDate", "DeletedDate", "Email", "KullaniciRolu", "Name", "PasswordHash", "PasswordSalt", "Status", "UpdatedDate", "UserName" },
                values: new object[] { new Guid("f9563bc3-20aa-4740-becf-dac3702a3e9a"), 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "narch@kodlama.io", null, null, new byte[] { 131, 186, 237, 24, 90, 40, 93, 4, 188, 71, 185, 100, 78, 66, 169, 20, 171, 86, 3, 246, 140, 29, 104, 77, 72, 166, 253, 186, 249, 17, 17, 136, 195, 0, 195, 4, 84, 36, 77, 114, 77, 12, 116, 198, 151, 224, 185, 153, 113, 92, 74, 119, 30, 148, 61, 23, 206, 218, 156, 54, 33, 69, 175, 136 }, new byte[] { 98, 167, 56, 129, 8, 36, 108, 248, 154, 46, 143, 61, 176, 206, 100, 113, 57, 38, 4, 27, 220, 183, 174, 162, 227, 137, 222, 72, 82, 95, 94, 59, 12, 139, 34, 20, 234, 199, 105, 70, 63, 83, 46, 27, 222, 251, 120, 206, 218, 98, 162, 149, 82, 237, 145, 130, 52, 7, 9, 5, 191, 50, 241, 232, 93, 40, 35, 208, 98, 69, 8, 244, 199, 77, 226, 213, 7, 187, 93, 6, 171, 67, 217, 50, 78, 85, 184, 28, 231, 185, 102, 133, 128, 241, 107, 240, 149, 31, 173, 192, 248, 177, 127, 19, 60, 181, 172, 247, 253, 230, 229, 213, 202, 246, 74, 114, 149, 70, 183, 201, 241, 147, 175, 167, 171, 254, 68, 117 }, true, null, null });

            migrationBuilder.InsertData(
                table: "UserOperationClaims",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "OperationClaimId", "UpdatedDate", "UserId" },
                values: new object[] { new Guid("69af0f3b-b0c8-4d40-9d19-892568cff044"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, null, new Guid("f9563bc3-20aa-4740-becf-dac3702a3e9a") });
        }
    }
}
