using GameCatalog.Api.DataBaseModel;
using GameCatalog.Api.Model;

namespace GameCatalog.Api.Interfaces.Repository
{
    public interface IUpdate_Many_Repository
    {
        Task Update_Many_grade_async(List<Card> cards);
    }
}
