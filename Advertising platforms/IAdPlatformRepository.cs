using Advertising_platforms.Model;

namespace Advertising_platforms
{
    public interface IAdPlatformRepository
    {
        List<AdPlatform> GetAll();
        void SaveAll(List<AdPlatform> platforms);
        void ClearAll();

    }
}
