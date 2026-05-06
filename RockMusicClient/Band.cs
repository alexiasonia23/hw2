namespace RockMusicClient
{
    public class Band
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Genre { get; set; } = "";
        public int FormedYear { get; set; }
        public string Country { get; set; } = "";
        public bool IsActive { get; set; }
    }
}