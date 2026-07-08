using System.Net.Http.Headers;
using System.Text.Json;

namespace Veterinaria.API.Services;

public class ImageKitService
{
    private readonly string _uploadUrl = "https://upload.imagekit.io/api/v1/files/upload";
    private readonly string _privateKey;
    private readonly string _urlEndpoint;
    private readonly ILogger<ImageKitService> _logger;

    public ImageKitService(IConfiguration config, ILogger<ImageKitService> logger)
    {
        _privateKey = config["ImageKit:PrivateKey"]!;
        _urlEndpoint = config["ImageKit:UrlEndpoint"]!;
        _logger = logger;
    }

    public async Task<string?> SubirArchivoAsync(Stream archivoStream, string nombreArchivo)
    {
        try
        {
            using var client = new HttpClient();
            var byteArray = System.Text.Encoding.ASCII.GetBytes($"{_privateKey}:");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));

            using var content = new MultipartFormDataContent();
            content.Add(new StreamContent(archivoStream), "file", nombreArchivo);
            content.Add(new StringContent(nombreArchivo), "fileName");

            var response = await client.PostAsync(_uploadUrl, content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);
            var url = doc.RootElement.GetProperty("url").GetString();
            _logger.LogInformation("Archivo subido a ImageKit: {Url}", url);
            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al subir archivo a ImageKit");
            return null;
        }
    }
}
