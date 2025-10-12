using Microsoft.EntityFrameworkCore;

namespace Paczkoranking.Data;

public class ApplicationRepository(ApplicationDbContext context)
{
    private (DateTime, List<string>?) _cachedCities = (DateTime.MinValue, null);
    
    public async Task<IList<string>> GetCities()
    {
        if (_cachedCities.Item1 < DateTime.UtcNow.AddMinutes(-10) && _cachedCities.Item2 != null)
        {
            return _cachedCities.Item2;
        }
        
        _cachedCities.Item1 = DateTime.UtcNow;
        _cachedCities.Item2 = await context.Paczkomats
            .Select(p => p.City)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
        
        return _cachedCities.Item2;
    }
}