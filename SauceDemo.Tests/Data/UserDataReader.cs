using System.Text.Json;

namespace SauceDemo.Tests.Data;

public static class UserDataReader
{
    public static IReadOnlyList<LoginCase> LoadAll()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "users.json");
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<LoginCase[]>(json)
            ?? throw new InvalidDataException("Khong doc duoc du lieu tu Data/users.json.");
    }
}
