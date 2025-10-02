using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationLibrary
{
    public class ConfigurationItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Type { get; set; } = null!; 
        public string Value { get; set; } = null!; 
        public bool IsActive { get; set; }
        public string ApplicationName { get; set; } = null!;
    }

}
