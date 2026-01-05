using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TripBookingSystem.Migrations
{
    /// <inheritdoc />
    public partial class FixTripImageRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbTrips_TbImages_ImageId",
                table: "TbTrips");

            migrationBuilder.DropIndex(
                name: "IX_TbTrips_ImageId",
                table: "TbTrips");

            migrationBuilder.DropColumn(
                name: "ImageId",
                table: "TbTrips");

            migrationBuilder.AddColumn<int>(
                name: "TripId",
                table: "TbImages",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbImages_TripId",
                table: "TbImages",
                column: "TripId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbImages_TbTrips_TripId",
                table: "TbImages",
                column: "TripId",
                principalTable: "TbTrips",
                principalColumn: "TripId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TbImages_TbTrips_TripId",
                table: "TbImages");

            migrationBuilder.DropIndex(
                name: "IX_TbImages_TripId",
                table: "TbImages");

            migrationBuilder.DropColumn(
                name: "TripId",
                table: "TbImages");

            migrationBuilder.AddColumn<int>(
                name: "ImageId",
                table: "TbTrips",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TbTrips_ImageId",
                table: "TbTrips",
                column: "ImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_TbTrips_TbImages_ImageId",
                table: "TbTrips",
                column: "ImageId",
                principalTable: "TbImages",
                principalColumn: "ImageId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
