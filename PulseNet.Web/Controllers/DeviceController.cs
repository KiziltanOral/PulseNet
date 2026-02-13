using Microsoft.AspNetCore.Mvc;
using PulseNet.Application.Services.Interface;

namespace PulseNet.Web.Controllers
{
    public class DeviceController : Controller
    {
        private readonly IDeviceService _deviceService;

        public DeviceController(IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        public async Task<IActionResult> Index(string? search, string? vendor, bool? isNew)
        {
            var devices = await _deviceService.GetDevicesAsync(search, vendor, isNew);

            ViewBag.Vendors = await _deviceService.GetVendorsAsync();
            ViewBag.Search = search;
            ViewBag.Vendor = vendor;
            ViewBag.IsNew = isNew;

            return View(devices);
        }
    }
}
