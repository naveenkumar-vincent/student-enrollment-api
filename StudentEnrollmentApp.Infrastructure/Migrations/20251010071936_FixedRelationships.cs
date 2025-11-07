using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentEnrollmentApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixedRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicInfos_Courses_CourseId",
                table: "AcademicInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicInfos_Department_DepartmentId",
                table: "AcademicInfos");

            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Students_StudentId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Parents_Students_StudentId",
                table: "Parents");

            migrationBuilder.DropIndex(
                name: "IX_AcademicInfos_CourseId",
                table: "AcademicInfos");

            migrationBuilder.DropIndex(
                name: "IX_AcademicInfos_DepartmentId",
                table: "AcademicInfos");

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Students_StudentId",
                table: "Addresses",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parents_Students_StudentId",
                table: "Parents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Addresses_Students_StudentId",
                table: "Addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_Parents_Students_StudentId",
                table: "Parents");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicInfos_CourseId",
                table: "AcademicInfos",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicInfos_DepartmentId",
                table: "AcademicInfos",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicInfos_Courses_CourseId",
                table: "AcademicInfos",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicInfos_Department_DepartmentId",
                table: "AcademicInfos",
                column: "DepartmentId",
                principalTable: "Department",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Addresses_Students_StudentId",
                table: "Addresses",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Parents_Students_StudentId",
                table: "Parents",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "StudentId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
