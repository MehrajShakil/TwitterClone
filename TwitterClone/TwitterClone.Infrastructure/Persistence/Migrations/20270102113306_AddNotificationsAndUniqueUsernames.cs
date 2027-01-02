using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationsAndUniqueUsernames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Usernames become unique, ignoring case, so an @mention points at one person.
            // First rename duplicates: the oldest account keeps the name, the others get a
            // number ("ana" -> "ana2"). Accounts from before usernames existed get "user2", "user3"...
            // A username has at most 15 characters, so a long one is shortened to fit the number.
            migrationBuilder.Sql("""
                DO $$
                DECLARE
                    account record;
                    base text;
                    candidate text;
                    n int;
                BEGIN
                    FOR account IN
                        SELECT "Id", "Username"
                        FROM (
                            SELECT "Id", "Username", "CreatedAt",
                                   row_number() OVER (PARTITION BY lower("Username") ORDER BY "CreatedAt", "Id") AS position
                            FROM "Users"
                        ) AS ranked
                        WHERE position > 1 OR "Username" = ''
                        ORDER BY "CreatedAt", "Id"
                    LOOP
                        base := CASE WHEN account."Username" = '' THEN 'user' ELSE account."Username" END;
                        n := 1;
                        LOOP
                            n := n + 1;
                            candidate := left(base, 15 - length(n::text)) || n;
                            EXIT WHEN NOT EXISTS (SELECT 1 FROM "Users" WHERE lower("Username") = lower(candidate));
                        END LOOP;
                        UPDATE "Users" SET "Username" = candidate WHERE "Id" = account."Id";
                    END LOOP;
                END $$;
                """);

            migrationBuilder.Sql("""CREATE UNIQUE INDEX "IX_Users_Username_Lower" ON "Users" (lower("Username"));""");

            migrationBuilder.CreateTable(
                name: "notifications",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TriggeredByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    TweetId = table.Column<Guid>(type: "uuid", nullable: true),
                    CommentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    IsRead = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifiedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: false),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notifications_Users_TriggeredByUserId",
                        column: x => x.TriggeredByUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notifications_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notifications_comments_CommentId",
                        column: x => x.CommentId,
                        principalTable: "comments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_notifications_tweets_TweetId",
                        column: x => x.TweetId,
                        principalTable: "tweets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_notifications_CommentId",
                table: "notifications",
                column: "CommentId");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_TriggeredByUserId",
                table: "notifications",
                column: "TriggeredByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_TweetId",
                table: "notifications",
                column: "TweetId");

            migrationBuilder.CreateIndex(
                name: "IX_notifications_UserId_CreatedAt",
                table: "notifications",
                columns: new[] { "UserId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "notifications");

            // Renamed usernames stay renamed.
            migrationBuilder.Sql("""DROP INDEX "IX_Users_Username_Lower";""");
        }
    }
}
