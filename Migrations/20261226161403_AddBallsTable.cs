using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Krikbuzz.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBallsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ball_Matches_MatchId",
                table: "Ball");

            migrationBuilder.DropForeignKey(
                name: "FK_Prediction_Matches_MatchId",
                table: "Prediction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Prediction",
                table: "Prediction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ball",
                table: "Ball");

            migrationBuilder.RenameTable(
                name: "Prediction",
                newName: "Predictions");

            migrationBuilder.RenameTable(
                name: "Ball",
                newName: "Balls");

            migrationBuilder.RenameIndex(
                name: "IX_Prediction_MatchId",
                table: "Predictions",
                newName: "IX_Predictions_MatchId");

            migrationBuilder.RenameIndex(
                name: "IX_Ball_MatchId",
                table: "Balls",
                newName: "IX_Balls_MatchId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Predictions",
                table: "Predictions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Balls",
                table: "Balls",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatchId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Balls_Matches_MatchId",
                table: "Balls",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Predictions_Matches_MatchId",
                table: "Predictions",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Balls_Matches_MatchId",
                table: "Balls");

            migrationBuilder.DropForeignKey(
                name: "FK_Predictions_Matches_MatchId",
                table: "Predictions");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Predictions",
                table: "Predictions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Balls",
                table: "Balls");

            migrationBuilder.RenameTable(
                name: "Predictions",
                newName: "Prediction");

            migrationBuilder.RenameTable(
                name: "Balls",
                newName: "Ball");

            migrationBuilder.RenameIndex(
                name: "IX_Predictions_MatchId",
                table: "Prediction",
                newName: "IX_Prediction_MatchId");

            migrationBuilder.RenameIndex(
                name: "IX_Balls_MatchId",
                table: "Ball",
                newName: "IX_Ball_MatchId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Prediction",
                table: "Prediction",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ball",
                table: "Ball",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ball_Matches_MatchId",
                table: "Ball",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Prediction_Matches_MatchId",
                table: "Prediction",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
