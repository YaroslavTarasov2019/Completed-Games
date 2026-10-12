using System.Runtime.Serialization;

namespace GameCatalog.Api.Model;

public class CatalogModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int ImagePath { get; set; }
    public int Serie { get; set; }
    public int Year { get; set; }
    public int Count { get; set; }

    public bool HasOpenWannaReplayEntry { get; set; }
    public bool HasOpenWishListEntry { get; set; }
    public bool HasOpenAchievementPercentInShopEntry { get; set; }
    /*   
    public string Epic { get; set; } = string.Empty;
    public string Steam { get; set; } = string.Empty;
    public string Uplay { get; set; } = string.Empty;
    public int Grade { get; set; }
    */
}
