using GameCatalog.Api.DataBaseModel;
using Microsoft.EntityFrameworkCore;

namespace GameCatalog.Api.Contexts;

public class DBContext(DbContextOptions<DBContext> options) : DbContext(options)
{
    public DbSet<Achievement> Achievement { get; set; }
    public DbSet<AchievementHighDifficulty> AchievementHighDifficulty { get; set; }
    public DbSet<AchievementPercentInShop> AchievementPercentInShop { get; set; }
    public DbSet<AchievementPercentInGame> AchievementPercentInGame { get; set; }
    public DbSet<Game> Game { get; set; }
    public DbSet<Country> Country { get; set; }
    public DbSet<Company> Company { get; set; }
    public DbSet<Setting> Setting { get; set; }
    public DbSet<DeveloperAndPublisher> DeveloperAndPublisher { get; set; }
    public DbSet<DLC> DLC { get; set; }
    public DbSet<GamePlatform> GamePlatform { get; set; }
    public DbSet<Platform> Platform { get; set; }
    public DbSet<OwnListGame> OwnListGame { get; set; }
    public DbSet<Own> Own { get; set; }
    public DbSet<Comment> Comment { get; set; }
    public DbSet<Language> Language { get; set; }
    public DbSet<GameLanguage> GameLanguage { get; set; }
    public DbSet<Grade> Grade { get; set; }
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
    public DbSet<Tag> Tag { get; set; }
    public DbSet<ReleaseDate> ReleaseDate { get; set; }
    public DbSet<Note> Note { get; set; }
    public DbSet<GameTag> GameTag { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>()
            .Property(c => c.Rate_to_sek)
            .HasPrecision(18, 6);


        modelBuilder.Entity<WannaReplayGame>()
            .HasOne(x => x.Game)
            .WithMany(x => x.WannaReplayGames)
            .HasForeignKey(x => x.Id_Game);

        modelBuilder.Entity<WishList>()
            .HasOne(x => x.Game)
            .WithMany(x => x.Wishlists)
            .HasForeignKey(x => x.Id_Game);

        modelBuilder.Entity<AchievementPercentInShop>()
            .HasOne(x => x.Game)
            .WithMany(x => x.AchievementPercentInShops)
            .HasForeignKey(x => x.GameId);
    }
}
