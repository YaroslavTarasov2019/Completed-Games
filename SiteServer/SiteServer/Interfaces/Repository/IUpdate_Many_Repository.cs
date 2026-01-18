using SiteServer.DataBaseModel;
using SiteServer.Model;

namespace SiteServer.Interfaces.Repository
{
    public interface IUpdate_Many_Repository
    {
        Task Update_Many_grade_async(List<Card> cards);
    }
}
