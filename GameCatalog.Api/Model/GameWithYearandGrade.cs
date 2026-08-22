using GameCatalog.Api.DataBaseModel;

namespace GameCatalog.Api.Model
{
    public class GameWithYearandGrade
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public Grade? FirstGrade { get; set; }
    }
}
