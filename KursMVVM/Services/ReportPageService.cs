using KursMVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace KursMVVM.Services
{
    public class ReportPageService
    {
        HttpClient client = new HttpClient();

        private async Task<List<T>> GetList<T>(string url)
        {
            var list = await client.GetFromJsonAsync<List<T>>("https://localhost:7034/" + url);
            if (list != null) return list;
            return new List<T>();
        }

        // Отчет 1. Сводка по цехам
        public async Task<List<WorkshopSummaryReport>> GetWorkshopSummary()
        {
            var workshops = await GetList<Workshop>("api/Workshops");
            var workers = await GetList<Worker>("api/Workers");
            var receipts = await GetList<Receipt>("api/Receipts");
            var clothings = await GetList<SpecialClothing>("api/Workwears");

            var result = workshops.Select(w =>
            {
                var workshopWorkers = workers.Where(worker => worker.WorkshopId == w.Id).ToList();
                var workshopWorkerIds = workshopWorkers.Select(worker => worker.Id).ToList();
                var workshopReceipts = receipts.Where(r => workshopWorkerIds.Contains(r.WorkerId)).ToList();
                var totalCost = workshopReceipts
                    .Select(r => new
                    {
                        Receipt = r,
                        Worker = workshopWorkers.FirstOrDefault(worker => worker.Id == r.WorkerId),
                        Clothing = clothings.FirstOrDefault(c => c.Id == r.ClothingId)
                    })
                    .Where(x => x.Worker != null && x.Clothing != null)
                    .Sum(x => x.Clothing!.UnitCost * (1 - (double)x.Worker!.Discount / 100.0));
                return new WorkshopSummaryReport
                {
                    WorkshopName = w.Name,
                    WorkerCount = workshopWorkerIds.Distinct().Count(),
                    ReceiptCount = workshopReceipts.Select(r => r.Id).Distinct().Count(),
                    TotalCost = totalCost
                };
            }).ToList();
            return result;
        }

        // Отчет 2. Обеспеченность работников спецодеждой
        public async Task<List<WorkerProvisionReport>> GetWorkerProvision()
        {
            var workers = await GetList<Worker>("api/Workers");
            var workshops = await GetList<Workshop>("api/Workshops");
            var receipts = await GetList<Receipt>("api/Receipts");
            var result = new List<WorkerProvisionReport>();
            foreach (var worker in workers)
            {
                var workerReceipts = receipts.Where(r => r.WorkerId == worker.Id).ToList();
                result.Add(new WorkerProvisionReport
                {
                    FIO = worker.FIO,
                    Position = worker.Position,
                    WorkshopName = workshops.FirstOrDefault(w => w.Id == worker.WorkshopId)?.Name ?? "",
                    ClothingTypesCount = workerReceipts.Select(r => r.ClothingId).Distinct().Count(),
                    LastReceiptDate = workerReceipts.Count > 0 ? workerReceipts.Max(r => r.DateReceived).ToString("dd.MM.yyyy") : "-"
                });
            }
            return result;
        }

        // Отчет 3. Спецодежда с истекающим сроком носки
        public async Task<List<ExpiringClothingReport>> GetExpiringClothing()
        {
            var receipts = await GetList<Receipt>("api/Receipts");
            var workers = await GetList<Worker>("api/Workers");
            var clothings = await GetList<SpecialClothing>("api/Workwears");
            var today = DateTime.Now;
            var result = new List<ExpiringClothingReport>();
            foreach (var r in receipts)
            {
                var worker = workers.FirstOrDefault(w => w.Id == r.WorkerId);
                var clothing = clothings.FirstOrDefault(c => c.Id == r.ClothingId);
                if (worker == null || clothing == null) continue;
                var monthsUsed = (today.Year - r.DateReceived.Year) * 12 + today.Month - r.DateReceived.Month;
                var monthsLeft = clothing.WearPeriod - monthsUsed;
                if (monthsLeft <= 3 && monthsLeft >= 0)
                {
                    result.Add(new ExpiringClothingReport
                    {
                        ClothingType = clothing.Type,
                        DateReceived = r.DateReceived.ToString("dd.MM.yyyy"),
                        WorkerFIO = worker.FIO,
                        MonthsLeft = monthsLeft
                    });
                }
            }
            return result.OrderBy(r => r.MonthsLeft).ToList();
        }

        // Отчет 4. Невостребованная спецодежда
        public async Task<List<UnusedClothingReport>> GetUnusedClothing()
        {
            var receipts = await GetList<Receipt>("api/Receipts");
            var clothings = await GetList<SpecialClothing>("api/Workwears");
            var usedIds = receipts.Select(r => r.ClothingId).Distinct().ToList();
            var unused = clothings.Where(c => !usedIds.Contains(c.Id)).ToList();
            return unused.Select(c => new UnusedClothingReport
            {
                ClothingType = c.Type,
                WearPeriod = c.WearPeriod,
                UnitCost = c.UnitCost
            }).ToList();
        }

        // Отчет 5. Стоимость обеспечения по цехам
        public async Task<List<WorkshopCostReport>> GetWorkshopCost()
        {
            var workshops = await GetList<Workshop>("api/Workshops");
            var workers = await GetList<Worker>("api/Workers");
            var receipts = await GetList<Receipt>("api/Receipts");
            var clothings = await GetList<SpecialClothing>("api/Workwears");

            var query = from w in workshops
                        join worker in workers on w.Id equals worker.WorkshopId
                        join r in receipts on worker.Id equals r.WorkerId
                        join c in clothings on r.ClothingId equals c.Id
                        select new { w.Name, Cost = c.UnitCost * (1 - (double)worker.Discount / 100.0) };

            var result = query
                .GroupBy(x => x.Name)
                .Select(g => new WorkshopCostReport
                {
                    WorkshopName = g.Key,
                    TotalCost = g.Sum(x => x.Cost)
                }).ToList();
            return result;
        }
    }

    public class WorkshopSummaryReport
    {
        public string WorkshopName { get; set; } = null!;
        public int WorkerCount { get; set; }
        public int ReceiptCount { get; set; }
        public double TotalCost { get; set; }
    }

    public class WorkerProvisionReport
    {
        public string FIO { get; set; } = null!;
        public string Position { get; set; } = null!;
        public string WorkshopName { get; set; } = null!;
        public int ClothingTypesCount { get; set; }
        public string LastReceiptDate { get; set; } = null!;
    }

    public class ExpiringClothingReport
    {
        public string ClothingType { get; set; } = null!;
        public string DateReceived { get; set; } = null!;
        public string WorkerFIO { get; set; } = null!;
        public int MonthsLeft { get; set; }
    }

    public class UnusedClothingReport
    {
        public string ClothingType { get; set; } = null!;
        public int WearPeriod { get; set; }
        public double UnitCost { get; set; }
    }

    public class WorkshopCostReport
    {
        public string WorkshopName { get; set; } = null!;
        public double TotalCost { get; set; }
    }
}
