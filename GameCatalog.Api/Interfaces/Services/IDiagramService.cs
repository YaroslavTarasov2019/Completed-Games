using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Services
{
    public interface IDiagramService
    {
        List<DataPoint> Diagrams_Choosing(string submitButton);
    }
}
