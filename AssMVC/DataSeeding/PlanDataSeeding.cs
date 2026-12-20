using AssMVC.Data;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using MVC_project.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MVC_project.DataSeeding
{
    public static class PlanDataSeeding
    {
        public static async Task seedAsync(AppDBContext Context,string seedfilesPath,ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if(!await Context.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFromJson<Plan>("plans.json", seedfilesPath);

                    if(plans.Count > 0)
                    {
                        Context.Plans.AddRange(plans);
                        logger.LogInformation($"Seeding data... Found {plans.Count}.");
                    }

                    if(Context.ChangeTracker.HasChanges())
                    {
                        await Context.SaveChangesAsync(ct);
                        logger.LogInformation("Plan data seeded successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding data.");
                throw;
            }
        }

        private static List<T> LoadDataFromJson<T>(string fileName, string FolderPath)
        {
            var FilePath = Path.Combine(FolderPath, fileName);

            if (!File.Exists(FilePath))
            {
                throw new FileNotFoundException($"The seed file '{fileName}' was not found in the folder '{FolderPath}'.");
            }

            var data = File.ReadAllText(FilePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options)!;
        }
    }
}
