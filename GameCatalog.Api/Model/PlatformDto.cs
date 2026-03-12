namespace GameCatalog.Api.Model
{
    public class PlatformDto
    {
        public int id { get; set; }
        public string device { get; set; } = string.Empty;
        public string emulator { get; set; } = string.Empty;
        public string version { get; set; } = string.Empty;
    }
}
