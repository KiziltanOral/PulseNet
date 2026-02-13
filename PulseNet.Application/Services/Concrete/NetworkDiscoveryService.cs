using PulseNet.Application.DTOs;
using PulseNet.Application.Services.Interface;
using System.Diagnostics;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

namespace PulseNet.Application.Services.Concrete
{
    public class NetworkDiscoveryService : INetworkDiscoveryService
    {
        // Subnet'i tarar, aktif cihazları bulur ve MAC adresleriyle birlikte döner
        public async Task<List<DiscoveredDeviceDto>> ScanSubnetAsync(string subnet, int concurrency = 50, int timeoutMs = 1000)
        {
            var ipAddresses = GenerateIpAddresses(subnet);
            var activeHosts = new List<string>();

            await Parallel.ForEachAsync(ipAddresses, new ParallelOptions
            {
                MaxDegreeOfParallelism = concurrency
            }, async (ip, ct) =>
            {
                if (await PingHostAsync(ip, timeoutMs))
                {
                    lock (activeHosts)
                    {
                        activeHosts.Add(ip);
                    }
                }
            });

            var arpTable = await GetArpTableAsync();

            var devices = new List<DiscoveredDeviceDto>();
            foreach (var ip in activeHosts)
            {
                var mac = arpTable.GetValueOrDefault(ip, string.Empty);
                if (!string.IsNullOrWhiteSpace(mac))
                {
                    devices.Add(new DiscoveredDeviceDto
                    {
                        IPAddress = ip,
                        MacAddress = mac
                    });
                }
            }

            return devices;
        }

        // CIDR formatındaki subnet'ten taranacak tüm IP adreslerini üretir (network ve broadcast hariç)
        private List<string> GenerateIpAddresses(string subnet)
        {
            var parts = subnet.Split('/');
            var ip = IPAddress.Parse(parts[0]);
            var prefixLength = int.Parse(parts[1]);

            var ipBytes = ip.GetAddressBytes();
            var ipUint = (uint)(ipBytes[0] << 24 | ipBytes[1] << 16 | ipBytes[2] << 8 | ipBytes[3]);

            var hostBits = 32 - prefixLength;
            var hostCount = (1 << hostBits) - 2;
            var networkAddress = ipUint & (uint.MaxValue << hostBits);

            var addresses = new List<string>();
            for (int i = 1; i <= hostCount; i++)
            {
                var hostIp = networkAddress + (uint)i;
                addresses.Add($"{(hostIp >> 24) & 0xFF}.{(hostIp >> 16) & 0xFF}.{(hostIp >> 8) & 0xFF}.{hostIp & 0xFF}");
            }

            return addresses;
        }

        // Belirtilen IP'ye ICMP ping atar, cevap gelirse true döner
        private async Task<bool> PingHostAsync(string ipAddress, int timeoutMs)
        {
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(ipAddress, timeoutMs);
                return reply.Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        // İşletim sisteminin ARP/neighbor tablosunu okur, IP-MAC eşleşmelerini dictionary olarak döner
        private async Task<Dictionary<string, string>> GetArpTableAsync()
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
            var command = isWindows ? "arp" : "ip";
            var arguments = isWindows ? "-a" : "neigh show";

            try
            {
                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = command,
                        Arguments = arguments,
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };

                process.Start();
                var output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();

                var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);

                foreach (var line in lines)
                {
                    if (isWindows)
                    {
                        ParseWindowsArpLine(line, result);
                    }
                    else
                    {
                        ParseLinuxArpLine(line, result);
                    }
                }
            }
            catch (Exception ex)
            {
                // ARP komutu başarısız oldu ama scan devam eder
                Console.WriteLine($"ARP tablosu okunamadı: {ex.Message}");
            }

            return result;
        }

        // Windows "arp -a" çıktısını parse eder (format: "192.168.1.1  aa-bb-cc-dd-ee-ff  dynamic")
        private void ParseWindowsArpLine(string line, Dictionary<string, string> result)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                var ip = parts[0].Trim();
                var mac = parts[1].Trim().Replace("-", ":").ToUpper();

                if (IPAddress.TryParse(ip, out _) && mac.Length == 17)
                {
                    result.TryAdd(ip, mac);
                }
            }
        }

        // Linux "ip neigh show" çıktısını parse eder (format: "192.168.1.1 dev eth0 lladdr aa:bb:cc:dd:ee:ff REACHABLE")
        private void ParseLinuxArpLine(string line, Dictionary<string, string> result)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var lladdrIndex = Array.IndexOf(parts, "lladdr");

            if (lladdrIndex >= 0 && lladdrIndex + 1 < parts.Length)
            {
                var ip = parts[0].Trim();
                var mac = parts[lladdrIndex + 1].Trim().ToUpper();

                if (IPAddress.TryParse(ip, out _) && mac.Length == 17)
                {
                    result.TryAdd(ip, mac);
                }
            }
        }
    }
}
