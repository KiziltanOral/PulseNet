# PulseNet

A network monitoring application that scans a given subnet to discover connected devices, resolves vendor/manufacturer information via MAC address OUI lookup, and visualizes results through an interactive dashboard.

## Features

- **Subnet Scanning:** Discovers active devices by sending parallel pings to all IPs in a CIDR-formatted subnet
- **MAC & Vendor Detection:** Retrieves MAC addresses from the ARP table and resolves manufacturer info using an offline OUI database
- **Device Tracking:** Records first seen / last seen timestamps and automatically flags new devices
- **Filtering:** Supports filtering by IP, MAC, vendor, and new device status
- **Dashboard:** KPI cards, vendor distribution (pie chart), and 14-day new device trend (line chart)
- **Concurrency Control:** Configurable concurrency limit and timeout to prevent network flooding
- **Cross-Platform:** Supports Windows (`arp -a`) and Linux (`ip neigh show`)

## Technologies

- .NET 8
- ASP.NET MVC (Razor Views)
- Entity Framework Core (InMemory)
- Chart.js
- xUnit

## Tested Environment

- **Operating System:** Windows 11
- **IDE:** Visual Studio 2022
- **Runtime:** .NET 8

## Discovery Method

The application uses a two-phase discovery approach:

1. **Ping (ICMP Echo Request):** All IP addresses in the subnet are pinged concurrently using `Parallel.ForEachAsync`. The `MaxDegreeOfParallelism` parameter enforces a concurrency limit (default: 50) to avoid flooding the network. IPs that respond are marked as active.

2. **ARP Table:** After pinging, the operating system's ARP/neighbor table is read to obtain MAC addresses for active IPs. On Windows, `arp -a` is executed; on Linux, `ip neigh show` is used. The first 3 bytes (OUI) of the MAC address are looked up in an offline OUI database to identify the device manufacturer.

**Note:** Devices that do not respond to ping (e.g., devices with active firewalls) cannot be detected. This is a known limitation of ICMP-based discovery.

## New Device Calculation

A device is flagged as **"New"** if its MAC address has never been recorded in the database before. The logic works as follows:

- During a scan, each discovered device's MAC address is compared against existing records
- **If the MAC address has never been seen before** → `IsNew = true` (new device)
- **If the MAC address already exists** → `IsNew = false`, `LastSeenAt` is updated (known device)

The new device count is displayed as a KPI on the dashboard and marked with a "New" badge in the device list.

## Architecture

The project follows Clean Architecture principles with 5 layers:

```
PulseNet.Domain          → Entities (Device, Scan), Enums (ScanStatus)
PulseNet.Application     → Services, Interfaces, DTOs
PulseNet.Infrastructure  → DbContext
PulseNet.Web             → Controllers, Views, Program.cs
PulseNet.Tests           → Unit tests (xUnit)
```

**Service Layers:**

| Service | Responsibility |
|---------|---------------|
| ScanService | Orchestrator service that manages scan operations |
| NetworkDiscoveryService | Device discovery via Ping + ARP |
| VendorService | Vendor resolution from MAC address using OUI |
| DeviceService | Device CRUD and statistics queries |
| DashboardService | KPI calculation, vendor distribution, trend data |

## Getting Started

```bash
git clone https://github.com/KiziltanOral/PulseNet.git
cd PulseNet
dotnet run --project PulseNet.Web
```

## Running Tests

```bash
dotnet test
```

**Test Coverage:**
- VendorServiceTests — OUI resolution (known MAC, unknown MAC, dash format, empty/null values)
- ScanServiceTests — New device detection and existing device update logic

## Screenshots

### Scan Page
Subnet CIDR input, optional concurrency/timeout settings, and scan history table.

### Device List
IP, MAC, Vendor, First Seen, Last Seen with filtering and search capabilities.

### Dashboard
Total devices, new devices, unknown vendor KPIs, vendor distribution pie chart, and 14-day trend line chart.

---

# PulseNet (TR)

Verilen bir subnet'i tarayarak ağa bağlı cihazları tespit eden, MAC adresi üzerinden vendor/üretici bilgisi çözümleyen ve sonuçları dashboard ile görselleştiren bir network monitoring uygulamasıdır.

## Özellikler

- **Subnet Tarama:** CIDR formatında girilen subnet'teki tüm IP'lere paralel ping atarak aktif cihazları keşfeder
- **MAC & Vendor Tespiti:** ARP tablosundan MAC adresi alır, OUI veritabanı ile üretici bilgisini çözümler
- **Cihaz Takibi:** İlk görülme / son görülme zamanlarını kaydeder, yeni cihazları otomatik işaretler
- **Filtreleme:** IP, MAC, vendor ve yeni cihaz filtrelerini destekler
- **Dashboard:** KPI kartları, vendor dağılımı (pie chart) ve 14 günlük yeni cihaz trendi (line chart)
- **Concurrency Control:** Ağı boğmamak için ayarlanabilir eşzamanlılık limiti ve timeout süresi
- **Cross-Platform:** Windows (`arp -a`) ve Linux (`ip neigh show`) desteği

## Teknolojiler

- .NET 8
- ASP.NET MVC (Razor Views)
- Entity Framework Core (InMemory)
- Chart.js
- xUnit

## Test Edilen Ortam

- **İşletim Sistemi:** Windows 11
- **IDE:** Visual Studio 2022
- **Runtime:** .NET 8

## Keşif Yöntemi

Uygulama iki aşamalı bir keşif yöntemi kullanır:

1. **Ping (ICMP Echo Request):** Subnet içindeki tüm IP adreslerine `Parallel.ForEachAsync` ile eşzamanlı ping atılır. `MaxDegreeOfParallelism` parametresi ile ağı boğmamak için eşzamanlılık limiti uygulanır (varsayılan: 50). Cevap veren IP'ler aktif cihaz olarak işaretlenir.

2. **ARP Tablosu:** Ping sonrası işletim sisteminin ARP/neighbor tablosu okunarak aktif IP'lerin MAC adresleri elde edilir. Windows'ta `arp -a`, Linux'ta `ip neigh show` komutu çalıştırılır. MAC adresinin ilk 3 byte'ı (OUI) offline OUI veritabanında aranarak cihazın üretici/vendor bilgisi tespit edilir.

**Not:** Ping'e cevap vermeyen cihazlar (firewall aktif olan cihazlar gibi) tespit edilemez. Bu, ICMP tabanlı keşfin bilinen bir kısıtıdır.

## Yeni Cihaz Hesaplama

Bir cihaz **"Yeni"** olarak işaretlenir eğer scan sırasında MAC adresi veritabanında daha önce hiç kaydedilmemişse. Hesaplama mantığı:

- Scan çalıştığında bulunan her cihazın MAC adresi veritabanındaki mevcut kayıtlarla karşılaştırılır
- **MAC adresi daha önce hiç görülmemişse** → `IsNew = true` (yeni cihaz)
- **MAC adresi zaten kayıtlıysa** → `IsNew = false`, `LastSeenAt` güncellenir (bilinen cihaz)

Yeni cihaz sayısı dashboard'da KPI olarak gösterilir ve cihaz listesinde "Yeni" badge'i ile işaretlenir.

## Mimari

Proje Clean Architecture prensiplerine uygun olarak 5 katmanlı yapıda tasarlanmıştır:

```
PulseNet.Domain          → Entity'ler (Device, Scan), Enum'lar (ScanStatus)
PulseNet.Application     → Servisler, Interface'ler, DTO'lar
PulseNet.Infrastructure  → DbContext
PulseNet.Web             → Controllers, Views, Program.cs
PulseNet.Tests           → Unit testler (xUnit)
```

**Servis Katmanları:**

| Servis | Sorumluluk |
|--------|-----------|
| ScanService | Scan işlemlerini yöneten orchestrator servis |
| NetworkDiscoveryService | Ping + ARP ile cihaz keşfi |
| VendorService | MAC adresinden OUI ile vendor çözümleme |
| DeviceService | Cihaz CRUD ve istatistik sorguları |
| DashboardService | KPI hesaplama, vendor dağılımı, trend verileri |

## Çalıştırma

```bash
git clone https://github.com/KiziltanOral/PulseNet.git
cd PulseNet
dotnet run --project PulseNet.Web
```

## Testleri Çalıştırma

```bash
dotnet test
```

**Test Kapsamı:**
- VendorServiceTests — OUI çözümleme (bilinen MAC, bilinmeyen MAC, tire format, boş/null değerler)
- ScanServiceTests — Yeni cihaz tespiti ve mevcut cihaz güncelleme mantığı

## Ekran Görüntüleri

### Scan Başlat
Subnet CIDR girişi, opsiyonel concurrency/timeout ayarları ve scan geçmişi tablosu.

### Cihaz Listesi
IP, MAC, Vendor, İlk Görülme, Son Görülme bilgileri ile filtreleme ve arama özellikleri.

### Dashboard
Toplam cihaz, yeni cihaz, unknown vendor KPI'ları, vendor dağılımı pie chart ve 14 günlük trend line chart.
