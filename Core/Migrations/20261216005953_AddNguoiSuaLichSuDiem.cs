using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class AddNguoiSuaLichSuDiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "nguoi_sua",
                table: "LichSuSuaDiem",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.Sql(
                "UPDATE [LichSuSuaDiem] SET [nguoi_sua] = N'Không xác định (bản ghi cũ)' WHERE [nguoi_sua] IS NULL");

            migrationBuilder.AlterColumn<string>(
                name: "nguoi_sua",
                table: "LichSuSuaDiem",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "nguoi_sua",
                table: "LichSuSuaDiem");
        }
    }
}
