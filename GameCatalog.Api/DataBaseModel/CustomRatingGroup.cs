using System.ComponentModel.DataAnnotations;

namespace GameCatalog.Api.DataBaseModel
{
    public class CustomRatingGroup
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Player is required")]
        public int Player { get; set; }

        [Required(ErrorMessage = "GradeOfGroup is required")]
        public int GradeOfGroup { get; set; }
    }
}


/*
CREATE TABLE yaroslav09.dbo.customratinggrouplistgame (
    id INT PRIMARY KEY IDENTITY(1,1),
    gameId INT,
    customratinggroupId INT
);
*/