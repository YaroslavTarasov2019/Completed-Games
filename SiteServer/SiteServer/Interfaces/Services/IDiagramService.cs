using SiteServer.Model;

namespace SiteServer.Interfaces.Services
{
    public interface IDiagramService
    {
        List<DataPoint> Diagrams_Choosing(string submitButton);
    }
}
