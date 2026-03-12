using GameCatalog.Api.Model;
using GameCatalog.Api.Interfaces.Utility;
using GameCatalog.Api.Interfaces.Services;

namespace GameCatalog.Api.Services
{
    public class DiagramService : IDiagramService
    {
        private readonly IDiagramFuncModel _diagramFuncModel;
      
        public DiagramService(IDiagramFuncModel diagramFuncModel)
        {
            _diagramFuncModel = diagramFuncModel;
        }

        public List<DataPoint> Diagrams_Choosing(string submitButton) =>
            submitButton switch
            {
                "countryandpublishers" => _diagramFuncModel.Diagram_Country_and_Publishers(),
                "countryanddevelopers" => _diagramFuncModel.Diagram_Country_and_Developers(),
                "gradesandyaroslav" => _diagramFuncModel.Diagram_Grades_and(4),
                "gradesanddenys" => _diagramFuncModel.Diagram_Grades_and(3),
                "yaroslavvsdenys" => _diagramFuncModel.Diagram_Yaroslav_and_Denys(),
                "platforms" => _diagramFuncModel.Diagram_Platforms(),
                "years20th" => _diagramFuncModel.Diagram_Years_20th(),
                "years10th" => _diagramFuncModel.Diagram_Years_10th(),
                "years00th" => _diagramFuncModel.Diagram_Years_00th(),
                "years90th" => _diagramFuncModel.Diagram_Years_90th(),
                "yearsaverage" => _diagramFuncModel.Diagram_Years_Average(),
                "seriecount" => _diagramFuncModel.Diagram_Serie_Count(),
                "years" => _diagramFuncModel.Diagram_Years_90th_to_20th(),
                "languages" => _diagramFuncModel.Diagram_Languages(),
                _ => _diagramFuncModel.Diagram_Country_and_Publishers()
            };
    }
}
