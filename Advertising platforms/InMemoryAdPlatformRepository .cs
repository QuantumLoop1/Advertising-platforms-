using Advertising_platforms.Model;

namespace Advertising_platforms
{
    public class InMemoryAdPlatformRepository : IAdPlatformRepository
    {
        private List<AdPlatform> _platforms = new();

        public List<AdPlatform> GetAll() => _platforms;

        public void SaveAll(List<AdPlatform> platforms)
        {
            _platforms = platforms;
        }
        public void ClearAll()
        {
            _platforms.Clear();
        }
    }
}
