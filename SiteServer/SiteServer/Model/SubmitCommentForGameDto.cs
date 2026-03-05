using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SiteServer.Model
{
    public class SubmitCommentForGameDto
    {
        public int GameId { get; set; }
        public int UserId { get; set; }
        public string Value { get; set; } = string.Empty;
    }
}
