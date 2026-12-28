using ClinicSystem.Context;
using ClinicSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicSystem.DataSeeding
{
    public class ClinicDataSeeding
    {
        public static async Task SeedAsync( ClinicDbContext dbContext,  string folderPath, CancellationToken ct = default)
        {
            try
            {
                // Clinics first: doctors need their ClinicId
                await SeedSetAsync(dbContext, dbContext.Clinics, folderPath, "clinics.json", ct);
                await SeedSetAsync(dbContext, dbContext.Doctors, folderPath, "doctors.json", ct);
                await SeedSetAsync(dbContext, dbContext.Patients, folderPath, "patients.json", ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private static async Task SeedSetAsync<T>(ClinicDbContext dbContext, DbSet<T> set, string folderPath, string fileName, CancellationToken ct) where T : class
        {
            if (await set.AnyAsync(ct))
                return;

            set.AddRange(LoadFromJson<T>(folderPath, fileName));
            await dbContext.SaveChangesAsync(ct);
            Console.WriteLine($"Seeding {fileName} Successded");
        }

        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var fullPath = Path.Combine(folderPath, fileName);

            if (!File.Exists(fullPath))
                throw new FileNotFoundException();

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            return JsonSerializer.Deserialize<List<T>>(
                File.ReadAllText(fullPath), options
            ) ?? [];
        }
    }
}
