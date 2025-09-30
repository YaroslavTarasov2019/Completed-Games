using SiteServer.Utility;
using SiteServer.Model;

namespace SiteServer.Controllers.Diagram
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
                "countryandpublishers" => _diagramFuncModel.Button11_Click(),
                "countryanddevelopers" => _diagramFuncModel.Button12_Click(),
                "gradesandyaroslav" => _diagramFuncModel.Button13_Click(4),
                "gradesanddenys" => _diagramFuncModel.Button13_Click(3),
                "yaroslavvsdenys" => _diagramFuncModel.Button15_Click(),
                "platforms" => _diagramFuncModel.Button16_Click(),
                "years20th" => _diagramFuncModel.Button17_Click(),
                "years10th" => _diagramFuncModel.Button18_Click(),
                "years00th" => _diagramFuncModel.Button19_Click(),
                "years90th" => _diagramFuncModel.Button20_Click(),
                "yearsaverage" => _diagramFuncModel.Button21_Click(),
                "seriecount" => _diagramFuncModel.Button22_Click(),
                "years" => _diagramFuncModel.Button23_Click(),
                "languages" => _diagramFuncModel.Button24_Click(),
                _ => _diagramFuncModel.Button11_Click()
            };
    }
}
