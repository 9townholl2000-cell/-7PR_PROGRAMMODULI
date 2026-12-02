using Sherov_CulturalCenterAuth_6.Models;

namespace Sherov_CulturalCenterAuth_6.Services
{
    internal class DatabaseContextService
    {
        private static CulturalCenterEntities _dbContext;

        public static CulturalCenterEntities GetContext()
        {
            if (_dbContext == null)
            {
                _dbContext = new CulturalCenterEntities();
            }

            return _dbContext;
        }
    }
}