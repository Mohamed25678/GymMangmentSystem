using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymMangmentSystemDemo_02.DataSeeding
{
    public static class GymDataSeeding
    {

        public static async Task SeedAsync(GymDbContext dbContext,string seedFolderPath,ILogger looger,CancellationToken ct = default)
        {
            try
            {
                if(!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJsonFile<Plan>("Plans.json", seedFolderPath);
                    if(plans.Count>0)
                    {
                        dbContext.Plans.AddRange(plans);
                        looger.LogInformation($"Seeded{plans.Count}plans in RAM");

                    }
                }
                if (dbContext.ChangeTracker.HasChanges())
                    await dbContext.SaveChangesAsync();

            }
            catch(Exception ex)
            {
                looger.LogError(ex, "Gym Seeding Has Failed");
                throw;  
            }

        }
        private static List<T>LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if (File.Exists(filePath))
                throw new FileNotFoundException("Seeded File Not Found");

            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data,options) ?? [];
        }


    }
}
