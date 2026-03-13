using AkademiQRapidApi.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AkademiQRapidApi.Controllers
{
    public class YouTubeController : Controller
    {
        public async Task<IActionResult> Index(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return View();
            
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri($"https://youtube-mp36.p.rapidapi.com/dl?id={id}"),
                Headers =
    {
        { "x-rapidapi-key", "4c99b1a0afmsh34e28997fa4b27ap153bd4jsn7e01518865bb" },
        { "x-rapidapi-host", "youtube-mp36.p.rapidapi.com" },
    },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                var values=JsonConvert.DeserializeObject<YoutubeViewModel>(body);
                return View(values);
            }
           
        }
    }
}
