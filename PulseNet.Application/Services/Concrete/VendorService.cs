using PulseNet.Application.Services.Interface;
using System.Reflection;

namespace PulseNet.Application.Services.Concrete
{
    public class VendorService : IVendorService
    {
        private readonly Dictionary<string, string> _ouiTable;
        private readonly Assembly _assembly;

        public VendorService() : this(typeof(VendorService).Assembly)
        {
        }

        public VendorService(Assembly assembly)
        {
            _assembly = assembly;
            _ouiTable = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            LoadOuiData();
        }

        private void LoadOuiData()
        {
            try
            {
                var assembly = _assembly;
                var resourceName = assembly.GetManifestResourceNames().FirstOrDefault(r => r.EndsWith("oui.txt"));

                if (resourceName == null)
                {
                    Console.WriteLine("OUI dosyası bulunamadı.");
                    return;
                }

                using var stream = assembly.GetManifestResourceStream(resourceName);
                if (stream == null)
                {
                    Console.WriteLine("OUI dosyası okunamadı.");
                    return;
                }

                using var reader = new StreamReader(stream);
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!line.Contains("(hex)"))
                        continue;

                    var parts = line.Split("(hex)");
                    if (parts.Length < 2)
                        continue;

                    var oui = parts[0].Trim().Replace("-", ":");
                    var vendor = parts[1].Trim().TrimStart('\t');

                    if (!string.IsNullOrWhiteSpace(oui) && !string.IsNullOrWhiteSpace(vendor))
                    {
                        _ouiTable.TryAdd(oui, vendor);
                    }
                }

                Console.WriteLine($"OUI tablosu yüklendi: {_ouiTable.Count} vendor kaydı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"OUI dosyası yüklenirken hata oluştu: {ex.Message}");
            }
        }

        public string ResolveVendor(string macAddress)
        {
            if (string.IsNullOrWhiteSpace(macAddress))
            {
                return "Unknown";
            }

            var normalized = macAddress.Replace("-", ":").ToUpper();

            if (normalized.Length < 8)
            {
                return "Unknown";
            }

            var oui = normalized[..8];

            return _ouiTable.TryGetValue(oui, out var vendor) ? vendor : "Unknown";
        }
    }
}
