using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projekt.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Przedmioty",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Level = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Przedmioty", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Osoby",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Surname = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Discriminator = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    HourlyRate = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: true),
                    PrzedmiotId = table.Column<int>(type: "INTEGER", nullable: true),
                    PoziomNauczania = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Osoby", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Osoby_Przedmioty_PrzedmiotId",
                        column: x => x.PrzedmiotId,
                        principalTable: "Przedmioty",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Lekcje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TimeInMinutes = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Cost = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    TutorId = table.Column<int>(type: "INTEGER", nullable: false),
                    SubjectId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lekcje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Lekcje_Osoby_TutorId",
                        column: x => x.TutorId,
                        principalTable: "Osoby",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Lekcje_Przedmioty_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Przedmioty",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ocena",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumericGrade = table.Column<double>(type: "REAL", nullable: false),
                    Descripiton = table.Column<string>(type: "TEXT", nullable: false),
                    UczenId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ocena", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ocena_Osoby_UczenId",
                        column: x => x.UczenId,
                        principalTable: "Osoby",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TerminDostepnosci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Day = table.Column<int>(type: "INTEGER", nullable: false),
                    From = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    To = table.Column<TimeSpan>(type: "TEXT", nullable: false),
                    KorepetytorId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerminDostepnosci", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerminDostepnosci_Osoby_KorepetytorId",
                        column: x => x.KorepetytorId,
                        principalTable: "Osoby",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LekcjaUczen",
                columns: table => new
                {
                    LekcjaId = table.Column<int>(type: "INTEGER", nullable: false),
                    StudentsId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LekcjaUczen", x => new { x.LekcjaId, x.StudentsId });
                    table.ForeignKey(
                        name: "FK_LekcjaUczen_Lekcje_LekcjaId",
                        column: x => x.LekcjaId,
                        principalTable: "Lekcje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LekcjaUczen_Osoby_StudentsId",
                        column: x => x.StudentsId,
                        principalTable: "Osoby",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Platnosci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Amount = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Status = table.Column<string>(type: "TEXT", nullable: false),
                    Type = table.Column<string>(type: "TEXT", nullable: false),
                    LessonId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Platnosci", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Platnosci_Lekcje_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lekcje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LekcjaUczen_StudentsId",
                table: "LekcjaUczen",
                column: "StudentsId");

            migrationBuilder.CreateIndex(
                name: "IX_Lekcje_SubjectId",
                table: "Lekcje",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Lekcje_TutorId",
                table: "Lekcje",
                column: "TutorId");

            migrationBuilder.CreateIndex(
                name: "IX_Ocena_UczenId",
                table: "Ocena",
                column: "UczenId");

            migrationBuilder.CreateIndex(
                name: "IX_Osoby_PrzedmiotId",
                table: "Osoby",
                column: "PrzedmiotId");

            migrationBuilder.CreateIndex(
                name: "IX_Platnosci_LessonId",
                table: "Platnosci",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_TerminDostepnosci_KorepetytorId",
                table: "TerminDostepnosci",
                column: "KorepetytorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LekcjaUczen");

            migrationBuilder.DropTable(
                name: "Ocena");

            migrationBuilder.DropTable(
                name: "Platnosci");

            migrationBuilder.DropTable(
                name: "TerminDostepnosci");

            migrationBuilder.DropTable(
                name: "Lekcje");

            migrationBuilder.DropTable(
                name: "Osoby");

            migrationBuilder.DropTable(
                name: "Przedmioty");
        }
    }
}
