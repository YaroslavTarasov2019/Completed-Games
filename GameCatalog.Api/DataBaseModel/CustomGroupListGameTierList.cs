using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class CustomGroupListGameTierList
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "GameId is required")]
        public int GameId { get; set; }

        [Required(ErrorMessage = "CustomGroupId is required")]
        public int CustomGroupId { get; set; }

        [Required(ErrorMessage = "GradeInGroup is required")]
        public int GradeInGroup { get; set; }
    }
}
