
using Advertising_platforms.Model;
using System;

namespace Advertising_platforms
{
    public class AdPlatformService : IAdPlatformService
    {
        private readonly IAdPlatformRepository _repository;

        public AdPlatformService(IAdPlatformRepository repository)
        {
            _repository = repository;
        }

        public List<string> FindByLocation(string location)
        {
            var resultLocations = new List<string>();

            foreach (var platform in _repository.GetAll())
            {
                foreach (var local in platform.Locations)
                {
                    if (location.StartsWith(local))
                    {
                        resultLocations.Add(platform.Name);
                        break;
                    }
                }
            }

            return resultLocations;
        }

        public List<AdPlatform> ParseAdPlatformFile(string[] lines)
        {
            var platforms = new List<AdPlatform>();

            try
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i];

                    if (string.IsNullOrWhiteSpace(line))
                        continue; 

                    string[] parts = line.Split(':');

                    if (parts.Length != 2)
                    {
                        
                        continue; 
                    }

                    string name = parts[0].Trim();
                    if (string.IsNullOrEmpty(name))
                    {
                       
                        continue;
                    }

                    string[] locationsArray = parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries);

                   
                    var locations = locationsArray
                        .Select(loc => loc.Trim())
                        .Where(loc => !string.IsNullOrEmpty(loc))
                        .ToList();

                    platforms.Add(new AdPlatform
                    {
                        Name = name,
                        Locations = locations
                    });
                }
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($" Ошибка при обработке файла: {ex.Message}");
            }

            return platforms;
        }



    }
}
