using KursMVVM.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace KursMVVM.Services
{
    public class WorkersPageService : IDBService<Worker>
    {
        HttpClient client = new HttpClient();

        public async Task<List<Worker>> get()
        {
            var list = await client.GetFromJsonAsync<List<Worker>>("https://localhost:7034/api/Workers");
            var workshops = await client.GetFromJsonAsync<List<Workshop>>("https://localhost:7034/api/Workshops");
            if (list != null)
            {
                foreach (var worker in list)
                    worker.Workshop = workshops?.FirstOrDefault(w => w.Id == worker.WorkshopId)!;
                return list;
            }
            return null!;
        }
        public async Task Add(Worker worker)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PostAsJsonAsync("https://localhost:7034/api/Workers", worker);
            response.EnsureSuccessStatusCode();
        }
        public async Task Edit(Worker worker)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PutAsJsonAsync($"https://localhost:7034/api/Workers/{worker.Id}", worker);
            response.EnsureSuccessStatusCode();
        }
        public async Task Delete(int id)
        {
            try
            {
                var receipts = await client.GetFromJsonAsync<List<Receipt>>($"https://localhost:7034/api/Receipts?workerId={id}");
                if (receipts != null && receipts.Any())
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Невозможно удалить работника: у него есть получения спецодежды", ButtonEnum.Ok);
                    await box.ShowAsync();
                    return;
                }
                await ApiAuth.AuthorizeAsync(client);
                var response = await client.DeleteAsync($"https://localhost:7034/api/Workers/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }
        public async Task<Worker?> getById(int id)
        {
            var response = await client.GetAsync($"https://localhost:7034/api/Workers/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var worker = await response.Content.ReadFromJsonAsync<Worker>();
            if (worker != null)
            {
                var workshops = await client.GetFromJsonAsync<List<Workshop>>("https://localhost:7034/api/Workshops");
                worker.Workshop = workshops?.FirstOrDefault(w => w.Id == worker.WorkshopId)!;
            }
            return worker;
        }
    }
}
