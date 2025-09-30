using SiteServer.Model;

namespace SiteServer.Controllers.Diagram
{
    public interface IDiagramService
    {
        List<DataPoint> Diagrams_Choosing(string submitButton);
    }
}
