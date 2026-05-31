using Microsoft.EntityFrameworkCore;
using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Contexts
{
    public class DBContext : DbContext
    {
        public DbSet<Achievement> achievement { get; set; }
        public DbSet<ListGame> listgame { get; set; }
        public DbSet<Country> country { get; set; }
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
        public DbSet<CountWalkthrough> countWalkthrough { get; set; }
        public DbSet<Serie> serie { get; set; }
        public DbSet<ImportantWord> importantWord { get; set; }
        public DbSet<WannaReplayGame> wannaReplayGame { get; set; }
        public DbSet<WishList> wishList { get; set; }
        public DbSet<GameOfTheYear> gameOfTheYear { get; set; }
        public DbSet<ImageFile> imageFile { get; set; }
        public DbSet<Abbreviation> abbreviation { get; set; }
        public DbSet<CustomGroup> customGroup { get; set; }
        public DbSet<CustomGroupListGameTierList> customGroupListGameTierList { get; set; }
        public DbSet<CustomRatingGroup> customRatingGroup { get; set; }
        public DbSet<CustomRatingGroupListGame> customRatingGroupListGame { get; set; }
        public DbSet<CommentForGame> commentForGame { get; set; }
        public DbSet<CountPlayer> countPlayer { get; set; }
        public DbSet<Player> player { get; set; }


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
