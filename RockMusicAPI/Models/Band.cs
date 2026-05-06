namespace RockMusicAPI.Models
{
    public class Band
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public int FormedYear { get; set; }
        public string Country { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}