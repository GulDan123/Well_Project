using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Subsidiaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subsidiaries", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SubsoilPlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "Уникальный идентификатор участка недр")
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false, comment: "Наименование лицензионного участка недр")
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubsoilPlots", x => x.Id);
                },
                comment: "Лицензионные участки недр")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Ngdu",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SubsidiaryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ngdu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ngdu_Subsidiaries_SubsidiaryId",
                        column: x => x.SubsidiaryId,
                        principalTable: "Subsidiaries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Fields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "Уникальный идентификатор месторождения")
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, comment: "Наименование месторождения")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SubsoilPlotId = table.Column<int>(type: "int", nullable: false, comment: "Ссылка на лицензионный участок")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fields_SubsoilPlots_SubsoilPlotId",
                        column: x => x.SubsoilPlotId,
                        principalTable: "SubsoilPlots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Справочник месторождений")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Cdng",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "Уникальный идентификатор цеха")
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, comment: "Номер или название цеха (например: ЦДНГ-1)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    NgduId = table.Column<int>(type: "int", nullable: false, comment: "Ссылка на НГДУ, в которое входит цех")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cdng", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cdng_Ngdu_NgduId",
                        column: x => x.NgduId,
                        principalTable: "Ngdu",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Цеха добычи нефти и газа (ЦДНГ)")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WellPads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, comment: "Уникальный идентификатор кустовой площадки")
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, comment: "Номер или имя куста (например: Куст 104)")
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FieldId = table.Column<int>(type: "int", nullable: false, comment: "Ссылка на месторождение, где расположен куст"),
                    CdngId = table.Column<int>(type: "int", nullable: false, comment: "Ссылка на ЦДНГ, который обслуживает этот куст")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WellPads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WellPads_Cdng_CdngId",
                        column: x => x.CdngId,
                        principalTable: "Cdng",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WellPads_Fields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "Fields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Кустовые площадки (Кусты)")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Wells",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FlowRate = table.Column<double>(type: "double", nullable: false),
                    WellType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WaterCut = table.Column<double>(type: "double", nullable: true),
                    WellPadId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wells_WellPads_WellPadId",
                        column: x => x.WellPadId,
                        principalTable: "WellPads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Cdng_Name_NgduId",
                table: "Cdng",
                columns: new[] { "Name", "NgduId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cdng_NgduId",
                table: "Cdng",
                column: "NgduId");

            migrationBuilder.CreateIndex(
                name: "IX_Fields_Name_SubsoilPlotId",
                table: "Fields",
                columns: new[] { "Name", "SubsoilPlotId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fields_SubsoilPlotId",
                table: "Fields",
                column: "SubsoilPlotId");

            migrationBuilder.CreateIndex(
                name: "IX_Ngdu_Name_SubsidiaryId",
                table: "Ngdu",
                columns: new[] { "Name", "SubsidiaryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ngdu_SubsidiaryId",
                table: "Ngdu",
                column: "SubsidiaryId");

            migrationBuilder.CreateIndex(
                name: "IX_WellPads_CdngId",
                table: "WellPads",
                column: "CdngId");

            migrationBuilder.CreateIndex(
                name: "IX_WellPads_FieldId",
                table: "WellPads",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_WellPads_Name_FieldId",
                table: "WellPads",
                columns: new[] { "Name", "FieldId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wells_Name_WellPadId",
                table: "Wells",
                columns: new[] { "Name", "WellPadId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wells_WellPadId",
                table: "Wells",
                column: "WellPadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Wells");

            migrationBuilder.DropTable(
                name: "WellPads");

            migrationBuilder.DropTable(
                name: "Cdng");

            migrationBuilder.DropTable(
                name: "Fields");

            migrationBuilder.DropTable(
                name: "Ngdu");

            migrationBuilder.DropTable(
                name: "SubsoilPlots");

            migrationBuilder.DropTable(
                name: "Subsidiaries");
        }
    }
}
