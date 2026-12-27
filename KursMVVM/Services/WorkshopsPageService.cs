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
    public class WorkshopsPageService : IDBService<Workshop>
    {
        HttpClient client = new HttpClient();

        public async Task<List<Workshop>> get()
        {
            var list = await client.GetFromJsonAsync<List<Workshop>>("https://localhost:7034/api/Workshops");
            if (list != null) return list;
            return null!;
        }
        public async Task Add(Workshop workshop)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PostAsJsonAsync("https://localhost:7034/api/Workshops", workshop);
            response.EnsureSuccessStatusCode();
        }
        public async Task Edit(Workshop workshop)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PutAsJsonAsync($"https://localhost:7034/api/Workshops/{workshop.Id}", workshop);
            response.EnsureSuccessStatusCode();
        }
        public async Task Delete(int id)
        {
            try
            {
                var workers = await client.GetFromJsonAsync<List<Worker>>($"https://localhost:7034/api/Workers?workshopId={id}");
                if (workers != null && workers.Any())
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Невозможно удалить цех: в нём есть работники", ButtonEnum.Ok);
                    await box.ShowAsync();
                    return;
                }
                await ApiAuth.AuthorizeAsync(client);
                var response = await client.DeleteAsync($"https://localhost:7034/api/Workshops/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }
        public async Task<Workshop?> getById(int id)
        {
            var response = await client.GetAsync($"https://localhost:7034/api/Workshops/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<Workshop>();
        }
    }
}
