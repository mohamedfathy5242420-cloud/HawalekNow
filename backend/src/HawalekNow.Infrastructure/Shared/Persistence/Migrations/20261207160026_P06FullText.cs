using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HawalekNow.Infrastructure.Shared.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class P06FullText : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server forbids FULLTEXT DDL inside a user transaction. Each command is
            // independently repeatable if deployment stops before migration history is saved.
            migrationBuilder.Sql("""
                IF FULLTEXTSERVICEPROPERTY('IsFullTextInstalled')<>1
                    THROW 51031,N'SQL Server Full Text is required.',1;
                IF NOT EXISTS(SELECT 1 FROM sys.fulltext_languages WHERE lcid=0)
                    THROW 51032,N'Neutral word breaker is required for mixed language input.',1;
                IF NOT EXISTS(SELECT 1 FROM sys.fulltext_catalogs WHERE name=N'HawalekSearch')
                    EXEC(N'CREATE FULLTEXT CATALOG HawalekSearch WITH ACCENT_SENSITIVITY=ON');
                """, suppressTransaction: true);
            migrationBuilder.Sql("""
                IF NOT EXISTS(SELECT 1 FROM sys.fulltext_indexes WHERE object_id=OBJECT_ID(N'search.Documents'))
                    CREATE FULLTEXT INDEX ON search.Documents
                        (NameText LANGUAGE 0,SearchText LANGUAGE 0)
                        KEY INDEX PK_Documents ON HawalekSearch
                        WITH CHANGE_TRACKING AUTO,STOPLIST=OFF;
                """, suppressTransaction: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS(SELECT 1 FROM sys.fulltext_indexes WHERE object_id=OBJECT_ID(N'search.Documents'))
                    DROP FULLTEXT INDEX ON search.Documents;
                """, suppressTransaction: true);
            migrationBuilder.Sql("""
                IF EXISTS(SELECT 1 FROM sys.fulltext_catalogs WHERE name=N'HawalekSearch')
                    DROP FULLTEXT CATALOG HawalekSearch;
                """, suppressTransaction: true);
        }
    }
}
