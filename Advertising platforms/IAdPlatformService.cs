using Advertising_platforms.Model;

namespace Advertising_platforms
{
    public interface IAdPlatformService
    {
        public List<AdPlatform> ParseAdPlatformFile(string[] lines);
        List<string> FindByLocation(string location);
    }
}
