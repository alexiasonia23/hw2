using System.Net.Http.Json;

namespace RockMusicClient
{
    public class ApiService
    {
        private readonly HttpClient _http = new HttpClient();
        private const string Base = "http://localhost:5204/api/bands";

        public async Task<List<Band>> GetAllAsync(string? genre = null, string? country = null, bool? active = null)
        {
            var url = Base;
            var q = new List<string>();
            if (!string.IsNullOrEmpty(genre)) q.Add($"genre={Uri.EscapeDataString(genre)}");
            if (!string.IsNullOrEmpty(country)) q.Add($"country={Uri.EscapeDataString(country)}");
            if (active.HasValue) q.Add($"active={active.Value.ToString().ToLower()}");
            if (q.Count > 0) url += "?" + string.Join("&", q);
            return await _http.GetFromJsonAsync<List<Band>>(url) ?? new List<Band>();
        }

        public async Task CreateAsync(Band band)
        {
            var r = await _http.PostAsJsonAsync(Base, band);
            r.EnsureSuccessStatusCode();
        }

        public async Task UpdateAsync(Band band)
        {
            var r = await _http.PutAsJsonAsync($"{Base}/{band.Id}", band);
            r.EnsureSuccessStatusCode();
        }

        public async Task DeleteAsync(int id)
        {
            var r = await _http.DeleteAsync($"{Base}/{id}");
            r.EnsureSuccessStatusCode();
        }
    }
}