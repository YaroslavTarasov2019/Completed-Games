using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class GameLanguage
    {
        [Key]
        public int ID { get; set; }
        public int Game_ID { get; set; }
        public int Language_Id { get; set; }
    }
}