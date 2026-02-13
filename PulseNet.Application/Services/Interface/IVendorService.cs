namespace PulseNet.Application.Services.Interface
{
    /// <summary>
    /// MAC adresinin ilk 3 byte'ını (OUI) kullanarak cihazın üretici/vendor bilgisini çözümler.
    /// Offline OUI dosyasından veri okur, bulamazsa "Unknown" döner.
    /// </summary>
    public interface IVendorService
    {
        /// <summary>
        /// Verilen MAC adresinden üretici bilgisini döner.
        /// </summary>
        string ResolveVendor(string macAddress);
    }
}