using Microsoft.EntityFrameworkCore;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Contexts
{
    public class DBContext : DbContext
    {
        public DbSet<Achievement> Achievement { get; set; }
        public DbSet<AchievementHighDifficulty> achievementHighDifficulty { get; set; }
        public DbSet<AchievementPercentInShop> achievementPercentInShop { get; set; }
        public DbSet<AchievementPercentInGame> achievementPercentInGame { get; set; }
        public DbSet<Game> Game { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Company> company { get; set; }
        public DbSet<Setting> setting { get; set; }
        public DbSet<DeveloperAndPublisher> developerandpublisher { get; set; }
        public DbSet<DLC> dlc { get; set; }
        public DbSet<GamePlatform> gameplatform { get; set; }
        public DbSet<Platform> platform { get; set; }
        public DbSet<OwnListGame> ownListGame { get; set; }
        public DbSet<Own> own { get; set; }
        public DbSet<Comment> comment { get; set; }
        public DbSet<Language> language { get; set; }
        public DbSet<GameLanguage> gamelanguage { get; set; }
        public DbSet<Grade> grade { get; set; }
        public DbSet<CountWalkthrough> CountWalkthrough { get; set; }
        public DbSet<Serie> Serie { get; set; }
        public DbSet<ImportantWord> ImportantWord { get; set; }
        public DbSet<WannaReplayGame> WannaReplayGame { get; set; }
        public DbSet<WishList> WishList { get; set; }
        public DbSet<GameOfTheYear> GameOfTheYear { get; set; }
        public DbSet<Abbreviation> Abbreviation { get; set; }
        public DbSet<CustomRatingGroup> CustomRatingGroup { get; set; }
        public DbSet<CustomRatingGroupListGame> CustomRatingGroupListGame { get; set; }
        public DbSet<CommentForGame> CommentForGame { get; set; }
        public DbSet<CountPlayer> CountPlayer { get; set; }
        public DbSet<Player> Player { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Shop> Shop { get; set; }
        public DbSet<Currency> Currency { get; set; }


        // tables below is not finished yet
        public DbSet<Tag> tag { get; set; }
        public DbSet<ReleaseDate> releaseDate { get; set; }
        public DbSet<Note> note { get; set; }
        public DbSet<GameTag> gameTag { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "workstation id=yaroslav09.mssql.somee.com;packet size=4096;user id=YaroslavTarasov_SQLLogin_1;pwd=e9GsMDd899;data source=yaroslav09.mssql.somee.com;persist security info=False;initial catalog=yaroslav09;TrustServerCertificate=True";
            optionsBuilder.UseSqlServer(connectionString);
        } 
    }
}
