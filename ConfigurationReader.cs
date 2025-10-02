using System.Collections.Concurrent;


namespace ConfigurationLibrary
{
    public class ConfigurationReader
    {
        private readonly string _applicationName;
        private readonly IConfigurationStorage _storage;
        private readonly int _refreshIntervalMs;

        private ConcurrentDictionary<string, ConfigurationItem> _cache = new();

        private readonly System.Timers.Timer _timer;


        private ConfigurationReader(string applicationName, IConfigurationStorage storage, int refreshIntervalMs)
        {
            _applicationName = applicationName;
            _storage = storage ?? throw new ArgumentNullException(nameof(storage));
            _refreshIntervalMs = refreshIntervalMs;

            _timer = new System.Timers.Timer(_refreshIntervalMs);
            _timer.Elapsed += async (s, e) => await LoadConfigurationsAsync();
            _timer.Start();
        }

   
        public static async Task<ConfigurationReader> CreateAsync(
            string applicationName,
            string connectionString,
            int refreshIntervalMs)
        {
            var storage = new PostgresConfigurationStorage(connectionString);
            var reader = new ConfigurationReader(applicationName, storage, refreshIntervalMs);
            await reader.LoadConfigurationsAsync();
            return reader;
        }


        private async Task LoadConfigurationsAsync()
        {
            try
            {
                var configs = await _storage.GetActiveConfigurationsAsync(_applicationName);
                var newCache = new ConcurrentDictionary<string, ConfigurationItem>(
                    configs.ToDictionary(c => c.Name, c => c)
                );

                Interlocked.Exchange(ref _cache, newCache);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Konfigürasyon yüklenirken hata oluştu: {ex.Message}");
                Console.WriteLine("Son başarılı konfigürasyonlar kullanılmaya devam edilecek.");
            }
        }

        public T GetValue<T>(string key)
        {
            if (_cache.TryGetValue(key, out var item))
            {
                return (T)Convert.ChangeType(item.Value, typeof(T));
            }
            throw new KeyNotFoundException($"Key '{key}' bulunamadı.");
        }

        public List<string> GetAllKeys()
        {
            return _cache.Keys.ToList(); 
        }

        public string GetTypeOfKey(string key)
        {
            if (_cache.TryGetValue(key, out var item))
                return item.Type.ToLower();
            throw new KeyNotFoundException($"Key '{key}' bulunamadı.");
        }
    }
}
