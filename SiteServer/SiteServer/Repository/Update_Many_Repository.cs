using SiteServer.Contexts;
using SiteServer.DataBaseModel;
using SiteServer.Interfaces.Repository;
using SiteServer.Model;

namespace SiteServer.Repository
{
    public class Update_Many_Repository : IUpdate_Many_Repository
    {
        private readonly DBContext _context;

        public Update_Many_Repository(DBContext context)
        {
            _context = context;
        }

        public async Task Update_Many_grade_async(List<Card> cards)
        {
            foreach (var card in cards)
            {
                var existingCard = await _context.grade.FindAsync(card.Id);
                if (existingCard != null)
                    existingCard.Grade_Value = card.Line_New;
            }
            await _context.SaveChangesAsync();
        }
    }
}
