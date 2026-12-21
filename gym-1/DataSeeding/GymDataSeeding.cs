using gym_1.Context;
using gym_1.Entities;
using System.Text.Json;

namespace gym_1.DataSeeding
{
    public  static class GymDataSeeding
    {
        public static async Task seedAsync(GymDbContext dbContext, string seedPath, CancellationToken ct = default)
        {
            if (!dbContext.Plans.Any())
            {
                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);
                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("seeding failed");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData)?? [];
        }
    }
}
