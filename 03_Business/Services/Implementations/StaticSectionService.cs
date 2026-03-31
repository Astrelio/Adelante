using System.Linq;
using System.Threading.Tasks;
using _01_Entities.Core;
using _02_DataAccess.Repositories.Interfaces;
using _03_Business.Services.Interfaces;

namespace _03_Business.Services.Implementations;

public class StaticSectionService : IStaticSectionService
{
    private readonly IStaticSectionRepository _staticSectionRepository;

    public StaticSectionService(IStaticSectionRepository staticSectionRepository)
    {
        _staticSectionRepository = staticSectionRepository;
    }

    public async Task<StaticSection?> GetSectionByKeyAsync(string key)
    {
        var elements = await _staticSectionRepository.GetAllAsync();
        return elements.FirstOrDefault(s => s.SectionKey == key);
    }

    public async Task UpdateSectionAsync(StaticSection section)
    {
        await _staticSectionRepository.UpdateAsync(section);
    }
}
