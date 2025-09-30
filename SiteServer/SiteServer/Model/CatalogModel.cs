using System.Runtime.Serialization;

namespace SiteServer.Model
{
    public class CatalogModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ImagePath { get; set; }
        public int Serie { get; set; }
        public int Year { get; set; }
        public int Count { get; set; }
        public int CountFile = 0;
    }
}
