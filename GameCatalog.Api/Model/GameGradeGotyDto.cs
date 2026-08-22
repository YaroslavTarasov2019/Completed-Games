using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class GameGradeGotyDto
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public Grade? FirstGrade { get; set; }
        public GameOfTheYear? Goty { get; set; }
    }
}
