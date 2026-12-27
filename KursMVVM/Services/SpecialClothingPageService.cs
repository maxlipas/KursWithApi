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
    public class SpecialClothingPageService : IDBService<SpecialClothing>
    {
        HttpClient client = new HttpClient();

        public async Task<List<SpecialClothing>> get()
        {
            var list = await client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears");
            if (list != null) return list;
            return null!;
        }
        public async Task Add(SpecialClothing clothing)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PostAsJsonAsync("https://localhost:7034/api/Workwears", clothing);
            response.EnsureSuccessStatusCode();
        }
        public async Task Edit(SpecialClothing clothing)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PutAsJsonAsync($"https://localhost:7034/api/Workwears/{clothing.Id}", clothing);
            response.EnsureSuccessStatusCode();
        }
        public async Task Delete(int id)
        {
            try
            {
                var receipts = await client.GetFromJsonAsync<List<Receipt>>($"https://localhost:7034/api/Receipts?workwearId={id}");
                if (receipts != null && receipts.Any())
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Невозможно удалить спецодежду: она используется в получениях", ButtonEnum.Ok);
                    await box.ShowAsync();
                    return;
                }
                await ApiAuth.AuthorizeAsync(client);
                var response = await client.DeleteAsync($"https://localhost:7034/api/Workwears/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }
        public async Task<SpecialClothing?> getById(int id)
        {
            var response = await client.GetAsync($"https://localhost:7034/api/Workwears/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<SpecialClothing>();
        }
    }
}
