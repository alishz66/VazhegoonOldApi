using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Vazhegoon.DAL.Migrations
{
    public partial class vzToCodeFirst : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TblUser",
                keyColumn: "Id",
                keyValue: 1000);

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "TblUser",
                newName: "UserName");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "TblUser",
                newName: "ID");

            migrationBuilder.AlterColumn<string>(
                name: "UserName",
                table: "TblUser",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PasswordSalt",
                table: "TblUser",
                nullable: true,
                oldClrType: typeof(byte[]));

            migrationBuilder.AlterColumn<byte[]>(
                name: "PasswordHash",
                table: "TblUser",
                nullable: true,
                oldClrType: typeof(byte[]));

            migrationBuilder.AlterColumn<string>(
                name: "Mobile",
                table: "TblUser",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "TblUser",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 64);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "TblUser",
                maxLength: 128,
                nullable: true,
                oldClrType: typeof(string),
                oldMaxLength: 64);

            migrationBuilder.AddColumn<int>(
                name: "Coin",
                table: "TblUser",
                nullable: false,
                defaultValueSql: "((1000))");

            migrationBuilder.AddColumn<int>(
                name: "DifficultyLevel",
                table: "TblUser",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "TblUser",
                maxLength: 128,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FaildTryCount",
                table: "TblUser",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAdmin",
                table: "TblUser",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsBot",
                table: "TblUser",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastFaildTryDate",
                table: "TblUser",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginDate",
                table: "TblUser",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Password",
                table: "TblUser",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RegisterDate",
                table: "TblUser",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScorePoint",
                table: "TblUser",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WinPoint",
                table: "TblUser",
                nullable: true,
                defaultValueSql: "((0))");

            migrationBuilder.CreateTable(
                name: "TblArchivedGame",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    HostUserID = table.Column<int>(nullable: false),
                    GuestUserID = table.Column<int>(nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    HScore = table.Column<int>(nullable: false),
                    GScore = table.Column<int>(nullable: false),
                    GameType = table.Column<byte>(nullable: false),
                    HostWords = table.Column<string>(maxLength: 512, nullable: true),
                    GuestWords = table.Column<string>(maxLength: 512, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblArchivedGame", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TblArchivedGame_TblUser1",
                        column: x => x.GuestUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblArchivedGame_TblUser",
                        column: x => x.HostUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TblContactUs",
                columns: table => new
                {
                    Id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(maxLength: 64, nullable: true),
                    Number = table.Column<string>(unicode: false, maxLength: 32, nullable: true),
                    Email = table.Column<string>(maxLength: 128, nullable: true),
                    Date = table.Column<DateTime>(type: "datetime", nullable: true),
                    Description = table.Column<string>(nullable: true),
                    Answere = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblContactUs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TblFreeCoin",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false),
                    ChanceCount = table.Column<int>(nullable: false),
                    Choices = table.Column<string>(maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblFreeCoin", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblGameRequest",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    HostUserID = table.Column<int>(nullable: false),
                    RequestDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    GuestUserID = table.Column<int>(nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    IsEnd = table.Column<bool>(nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime", nullable: true),
                    HScore = table.Column<int>(nullable: false),
                    GScore = table.Column<int>(nullable: false),
                    GameType = table.Column<int>(nullable: false),
                    HostWords = table.Column<string>(nullable: true),
                    GuestWords = table.Column<string>(nullable: true),
                    WinnerUserID = table.Column<int>(nullable: true),
                    IsReady = table.Column<bool>(nullable: false),
                    Price = table.Column<int>(nullable: false),
                    HostLetHelpCount = table.Column<int>(nullable: true, defaultValueSql: "((0))"),
                    GuestLetHelpCount = table.Column<int>(nullable: true, defaultValueSql: "((0))"),
                    HostHelp = table.Column<string>(nullable: true),
                    GuestHelp = table.Column<string>(nullable: true),
                    HostExtraWord = table.Column<string>(nullable: false, defaultValueSql: "('')"),
                    GuestExtraWord = table.Column<string>(nullable: false, defaultValueSql: "(N'')"),
                    LeaverID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblGameRequest", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TblGameRequest_TblUser1",
                        column: x => x.GuestUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblGameRequest_TblUser",
                        column: x => x.HostUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TblGameType",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false),
                    GamePrice = table.Column<int>(nullable: false),
                    GameTime = table.Column<int>(nullable: false),
                    GameReward = table.Column<int>(nullable: false),
                    MinWordCount = table.Column<int>(nullable: false),
                    MaxWordCount = table.Column<int>(nullable: false, defaultValueSql: "((10))"),
                    HelpCount = table.Column<int>(nullable: false),
                    HelpPrice = table.Column<int>(nullable: false),
                    GameWinPoint = table.Column<int>(nullable: false),
                    GameDrawPoint = table.Column<int>(nullable: false),
                    GameLosePoint = table.Column<int>(nullable: false),
                    MinLetterCount = table.Column<int>(nullable: false, defaultValueSql: "((5))"),
                    ExtraWordCoin = table.Column<int>(nullable: false, defaultValueSql: "((5))"),
                    TournomentID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblGameType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblKnockoutTournoment",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(maxLength: 100, nullable: false),
                    Description = table.Column<string>(maxLength: 500, nullable: false),
                    MinPlayerCount = table.Column<int>(nullable: false),
                    MaxPlayerCount = table.Column<int>(nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsStart = table.Column<bool>(nullable: false),
                    IsEnd = table.Column<bool>(nullable: false),
                    RoundTime = table.Column<int>(nullable: false),
                    Price = table.Column<int>(nullable: false),
                    RoundRestTime = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblKnockoutTournoment", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblNewWord",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Word = table.Column<string>(maxLength: 50, nullable: false),
                    Length = table.Column<byte>(nullable: false),
                    ChooseCount = table.Column<int>(nullable: true, defaultValueSql: "((0))"),
                    IsConfirmed = table.Column<bool>(nullable: false),
                    UserId = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblNewWord", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblSetting",
                columns: table => new
                {
                    Title = table.Column<string>(maxLength: 64, nullable: false),
                    Value = table.Column<string>(type: "ntext", nullable: false),
                    id = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblSetting", x => x.Title);
                });

            migrationBuilder.CreateTable(
                name: "TblSiteStatistic",
                columns: table => new
                {
                    ID = table.Column<long>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    IPAddress = table.Column<string>(maxLength: 16, nullable: false),
                    PrevPage = table.Column<string>(maxLength: 1024, nullable: true),
                    VisitPage = table.Column<string>(maxLength: 1024, nullable: true),
                    Day = table.Column<int>(nullable: false),
                    Month = table.Column<int>(nullable: false),
                    Year = table.Column<int>(nullable: false),
                    Hour = table.Column<int>(nullable: false),
                    Minute = table.Column<int>(nullable: false),
                    Browser = table.Column<string>(maxLength: 20, nullable: true),
                    OS = table.Column<string>(maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblSiteStatistic", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblTotalStatistic",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    OSName = table.Column<string>(maxLength: 50, nullable: true),
                    OSCount = table.Column<int>(nullable: true),
                    BrowserName = table.Column<string>(maxLength: 50, nullable: true),
                    BrowserCount = table.Column<int>(nullable: true),
                    DayOfWeek = table.Column<string>(maxLength: 50, nullable: true),
                    DayOfWeekP = table.Column<string>(maxLength: 50, nullable: true),
                    DayOfWeekCount = table.Column<int>(nullable: true),
                    Month = table.Column<int>(nullable: true),
                    MonthCount = table.Column<int>(nullable: true),
                    Hour = table.Column<int>(nullable: true),
                    HourCount = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTotalStatistic", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblUserFreeCoin",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UserID = table.Column<int>(nullable: false),
                    LastFreeCoinDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblUserFreeCoin", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblUserToken",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    UserID = table.Column<int>(nullable: false),
                    Token = table.Column<string>(maxLength: 500, nullable: false),
                    ExpireTime = table.Column<DateTime>(type: "datetime", nullable: false),
                    IsValid = table.Column<bool>(nullable: false, defaultValueSql: "((1))")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblUserToken", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblWord",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    Word = table.Column<string>(maxLength: 7, nullable: false),
                    Length = table.Column<byte>(nullable: true),
                    ChooseCount = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblWord", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TblGameWord",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    WordCount = table.Column<int>(nullable: false),
                    LetterCount = table.Column<int>(nullable: false),
                    Words = table.Column<string>(nullable: false),
                    GameRequestID = table.Column<int>(nullable: false),
                    TotalScore = table.Column<int>(nullable: false),
                    GamePlanWordCount = table.Column<string>(nullable: false),
                    WordsNotInGame = table.Column<string>(nullable: false, defaultValueSql: "(N'')")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblGameWord", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TblGameWord_TblGameRequest",
                        column: x => x.GameRequestID,
                        principalTable: "TblGameRequest",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TblTournomentRound",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TournomentID = table.Column<int>(nullable: false),
                    RoundLevel = table.Column<int>(nullable: false),
                    IsEnd = table.Column<bool>(nullable: false),
                    RoundStartTime = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTournomentRound", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TblTournomentRound_TblKnockoutTournoment",
                        column: x => x.TournomentID,
                        principalTable: "TblKnockoutTournoment",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TblTournomentUser",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TournomentID = table.Column<int>(nullable: false),
                    UserID = table.Column<int>(nullable: false),
                    Rank = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTournomentUser", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TblTournomentUser_TblKnockoutTournoment",
                        column: x => x.TournomentID,
                        principalTable: "TblKnockoutTournoment",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblTournomentUser_TblUser",
                        column: x => x.UserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TblTRoundPlan",
                columns: table => new
                {
                    ID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    TRoundID = table.Column<int>(nullable: false),
                    FirstUserID = table.Column<int>(nullable: false),
                    SeccondUserID = table.Column<int>(nullable: false),
                    FirstUScore = table.Column<int>(nullable: false),
                    SeccondUScore = table.Column<int>(nullable: false),
                    WinnerUserID = table.Column<int>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblTRoundPlan", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TblTRoundPlan_TblUser",
                        column: x => x.FirstUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblTRoundPlan_TblUser1",
                        column: x => x.SeccondUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblTRoundPlan_TblTournomentRound",
                        column: x => x.TRoundID,
                        principalTable: "TblTournomentRound",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TblTRoundPlan_TblUser2",
                        column: x => x.WinnerUserID,
                        principalTable: "TblUser",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "TblUser",
                columns: new[] { "ID", "Coin", "DifficultyLevel", "Email", "FaildTryCount", "FirstName", "IsAdmin", "IsBot", "LastFaildTryDate", "LastLoginDate", "LastName", "Mobile", "Password", "PasswordHash", "PasswordSalt", "RegisterDate", "ScorePoint", "UserName" },
                values: new object[] { 1, 20000, null, "ali.shirazi.zand@gmail.com", null, "علی", true, false, null, null, "شیرازی", "09124754661", "", new byte[] { 132, 190, 23, 85, 92, 33, 18, 122, 101, 37, 96, 208, 182, 217, 211, 80, 56, 85, 67, 61, 225, 109, 171, 36, 190, 85, 125, 16, 126, 22, 54, 69, 225, 254, 124, 23, 51, 50, 21, 9, 99, 4, 97, 167, 117, 217, 9, 100, 118, 90, 235, 50, 71, 60, 165, 238, 200, 204, 33, 202, 245, 100, 183, 149 }, new byte[] { 229, 66, 165, 110, 142, 246, 55, 45, 100, 61, 169, 42, 6, 253, 223, 165, 244, 213, 148, 244, 172, 9, 194, 200, 239, 43, 13, 74, 232, 152, 199, 50, 166, 192, 102, 224, 218, 193, 178, 189, 81, 141, 220, 195, 113, 163, 222, 155, 9, 83, 254, 153, 255, 114, 6, 187, 39, 45, 2, 166, 199, 189, 121, 55, 34, 248, 51, 141, 41, 26, 101, 51, 50, 92, 15, 184, 194, 98, 230, 193, 90, 15, 239, 152, 25, 37, 222, 179, 239, 26, 67, 228, 250, 45, 31, 196, 32, 67, 136, 188, 110, 144, 43, 43, 197, 248, 255, 13, 46, 205, 12, 141, 105, 224, 200, 184, 35, 25, 168, 43, 222, 37, 67, 34, 13, 187, 144, 55 }, new DateTime(2019, 12, 13, 22, 23, 48, 897, DateTimeKind.Local).AddTicks(3689), null, "ali" });

            migrationBuilder.CreateIndex(
                name: "IX_TblArchivedGame_GuestUserID",
                table: "TblArchivedGame",
                column: "GuestUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblArchivedGame_HostUserID",
                table: "TblArchivedGame",
                column: "HostUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblGameRequest_GuestUserID",
                table: "TblGameRequest",
                column: "GuestUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblGameRequest_HostUserID",
                table: "TblGameRequest",
                column: "HostUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblGameWord_GameRequestID",
                table: "TblGameWord",
                column: "GameRequestID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTournomentRound_TournomentID",
                table: "TblTournomentRound",
                column: "TournomentID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTournomentUser_TournomentID",
                table: "TblTournomentUser",
                column: "TournomentID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTournomentUser_UserID",
                table: "TblTournomentUser",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTRoundPlan_FirstUserID",
                table: "TblTRoundPlan",
                column: "FirstUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTRoundPlan_SeccondUserID",
                table: "TblTRoundPlan",
                column: "SeccondUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTRoundPlan_TRoundID",
                table: "TblTRoundPlan",
                column: "TRoundID");

            migrationBuilder.CreateIndex(
                name: "IX_TblTRoundPlan_WinnerUserID",
                table: "TblTRoundPlan",
                column: "WinnerUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TblWord",
                table: "TblWord",
                column: "Word",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblArchivedGame");

            migrationBuilder.DropTable(
                name: "TblContactUs");

            migrationBuilder.DropTable(
                name: "TblFreeCoin");

            migrationBuilder.DropTable(
                name: "TblGameType");

            migrationBuilder.DropTable(
                name: "TblGameWord");

            migrationBuilder.DropTable(
                name: "TblNewWord");

            migrationBuilder.DropTable(
                name: "TblSetting");

            migrationBuilder.DropTable(
                name: "TblSiteStatistic");

            migrationBuilder.DropTable(
                name: "TblTotalStatistic");

            migrationBuilder.DropTable(
                name: "TblTournomentUser");

            migrationBuilder.DropTable(
                name: "TblTRoundPlan");

            migrationBuilder.DropTable(
                name: "TblUserFreeCoin");

            migrationBuilder.DropTable(
                name: "TblUserToken");

            migrationBuilder.DropTable(
                name: "TblWord");

            migrationBuilder.DropTable(
                name: "TblGameRequest");

            migrationBuilder.DropTable(
                name: "TblTournomentRound");

            migrationBuilder.DropTable(
                name: "TblKnockoutTournoment");

            migrationBuilder.DeleteData(
                table: "TblUser",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DropColumn(
                name: "Coin",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "DifficultyLevel",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "FaildTryCount",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "IsAdmin",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "IsBot",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "LastFaildTryDate",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "LastLoginDate",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "Password",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "RegisterDate",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "ScorePoint",
                table: "TblUser");

            migrationBuilder.DropColumn(
                name: "WinPoint",
                table: "TblUser");

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "TblUser",
                newName: "Username");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "TblUser",
                newName: "Id");

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "TblUser",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PasswordSalt",
                table: "TblUser",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldNullable: true);

            migrationBuilder.AlterColumn<byte[]>(
                name: "PasswordHash",
                table: "TblUser",
                nullable: false,
                oldClrType: typeof(byte[]),
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Mobile",
                table: "TblUser",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "TblUser",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "TblUser",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 128,
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "TblUser",
                columns: new[] { "Id", "FirstName", "LastName", "Mobile", "PasswordHash", "PasswordSalt", "Username" },
                values: new object[] { 1000, "مدیر", "سیستم", "9120000000", new byte[] { 132, 190, 23, 85, 92, 33, 18, 122, 101, 37, 96, 208, 182, 217, 211, 80, 56, 85, 67, 61, 225, 109, 171, 36, 190, 85, 125, 16, 126, 22, 54, 69, 225, 254, 124, 23, 51, 50, 21, 9, 99, 4, 97, 167, 117, 217, 9, 100, 118, 90, 235, 50, 71, 60, 165, 238, 200, 204, 33, 202, 245, 100, 183, 149 }, new byte[] { 229, 66, 165, 110, 142, 246, 55, 45, 100, 61, 169, 42, 6, 253, 223, 165, 244, 213, 148, 244, 172, 9, 194, 200, 239, 43, 13, 74, 232, 152, 199, 50, 166, 192, 102, 224, 218, 193, 178, 189, 81, 141, 220, 195, 113, 163, 222, 155, 9, 83, 254, 153, 255, 114, 6, 187, 39, 45, 2, 166, 199, 189, 121, 55, 34, 248, 51, 141, 41, 26, 101, 51, 50, 92, 15, 184, 194, 98, 230, 193, 90, 15, 239, 152, 25, 37, 222, 179, 239, 26, 67, 228, 250, 45, 31, 196, 32, 67, 136, 188, 110, 144, 43, 43, 197, 248, 255, 13, 46, 205, 12, 141, 105, 224, 200, 184, 35, 25, 168, 43, 222, 37, 67, 34, 13, 187, 144, 55 }, "admin" });
        }
    }
}
