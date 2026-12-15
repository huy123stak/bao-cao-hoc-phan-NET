using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Core.Migrations
{
    /// <inheritdoc />
    public partial class AddLichSuSuaDiem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LichSuSuaDiem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaSV = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    MaMon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    hoc_ky = table.Column<int>(type: "int", nullable: false),
                    diem_qua_trinh_cu = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    diem_thi_cu = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    diem_qua_trinh_moi = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    diem_thi_moi = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    thoi_gian_sua = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ly_do = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuSuaDiem", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LichSuSuaDiem_MaSV_MaMon_hoc_ky",
                table: "LichSuSuaDiem",
                columns: new[] { "MaSV", "MaMon", "hoc_ky" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LichSuSuaDiem");
        }
    }
}
