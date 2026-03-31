using System.Collections.Generic;
using System.Threading.Tasks;
using _01_Entities.Core;

namespace _03_Business.Services.Interfaces;

public interface IStaticSectionService
{
    Task<StaticSection?> GetSectionByKeyAsync(string key);
    Task UpdateSectionAsync(StaticSection section);
}
