using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationLibrary
{
    public interface IConfigurationStorage
    {
        Task<List<ConfigurationItem>> GetActiveConfigurationsAsync(string applicationName);
    }


}
