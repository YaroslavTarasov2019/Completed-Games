using System.ComponentModel.DataAnnotations;

namespace SiteServer.DataBaseModel
{
    public class Platform
    {
        public Platform()
        {

        }
        public Platform(int id, string nameplatform, string emulation, string version) 
        { 
            ID = id;
            Name = nameplatform;
            Emulator = emulation;
            Version = version;

            //Combined = $"{Name} {Emulator} {Version}";
        }

        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Emulator is required")]
        public string Emulator { get; set; } = string.Empty;

        [Required(ErrorMessage = "Version is required")]
        public string Version { get; set; } = string.Empty;

        //public string Combined { get; set; } = string.Empty;
    }
}