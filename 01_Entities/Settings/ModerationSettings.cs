using System.Collections.Generic;

namespace _01_Entities.Settings;

public class ModerationSettings
{
    // A list of profoundly bad words to filter out dynamically via appsettings.json
    public List<string> BannedWords { get; set; } = new List<string>();
}
