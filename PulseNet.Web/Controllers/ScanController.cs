using Microsoft.AspNetCore.Mvc;
using PulseNet.Application.DTOs;
using PulseNet.Application.Services.Interface;

namespace PulseNet.Web.Controllers
{
    public class ScanController : Controller
    {
        private readonly IScanService _scanService;

        public ScanController(IScanService scanService)
        {
            _scanService = scanService;
        }

        public async Task<IActionResult> Index()
        {
            var scans = await _scanService.GetAllScansAsync();
            return View(scans);
        }

        [HttpPost]
        public async Task<IActionResult> Start(ScanRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.Subnet))
            {
                TempData["Error"] = "Subnet alanı zorunludur.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var result = await _scanService.StartScanAsync(request);
                TempData["Success"] = $"Scan tamamlandı! {result.DeviceCount} cihaz bulundu, {result.NewDeviceCount} yeni.";
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Scan sırasında beklenmeyen bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
