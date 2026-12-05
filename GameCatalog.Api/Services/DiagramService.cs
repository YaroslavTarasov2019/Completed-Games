using GameCatalog.Api.Model;
using GameCatalog.Api.Interfaces.Utility;
using GameCatalog.Api.Interfaces.Services;

namespace GameCatalog.Api.Services;

public class DiagramService(IDiagramFuncModel diagramFuncModel) : IDiagramService
{
    public List<DataPoint> Diagrams_Choosing(string submitButton) =>
        submitButton switch
        {
            "countryandpublishers" => diagramFuncModel.Diagram_Country_and_Publishers(),
            "countryanddevelopers" => diagramFuncModel.Diagram_Country_and_Developers(),
            "gradesandyaroslav" => diagramFuncModel.Diagram_Grades_and(2),
            "gradesanddenys" => diagramFuncModel.Diagram_Grades_and(1),
            "yaroslavvsdenys" => diagramFuncModel.Diagram_Yaroslav_and_Denys(),
            "platforms" => diagramFuncModel.Diagram_Platforms(),
            "platformsdevicetype" => diagramFuncModel.Diagram_Platforms_Device_Type(),
            "years20th" => diagramFuncModel.Diagram_Years_20th(),
            "years10th" => diagramFuncModel.Diagram_Years_10th(),
            "years00th" => diagramFuncModel.Diagram_Years_00th(),
            "years90th" => diagramFuncModel.Diagram_Years_90th(),
            "yearsaverage" => diagramFuncModel.Diagram_Years_Average(),
            "seriecount" => diagramFuncModel.Diagram_Serie_Count(),
            "years" => diagramFuncModel.Diagram_Years_90th_to_20th(),
            "languages" => diagramFuncModel.Diagram_Languages(),
            _ => diagramFuncModel.Diagram_Country_and_Publishers()
        };
}
