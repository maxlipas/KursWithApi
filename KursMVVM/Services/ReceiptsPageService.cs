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
    public class ReceiptsPageService : IDBService<Receipt>
    {
        HttpClient client = new HttpClient();

        public async Task<List<Receipt>> get()
        {
            var list = await client.GetFromJsonAsync<List<Receipt>>("https://localhost:7034/api/Receipts");
            var workers = await client.GetFromJsonAsync<List<Worker>>("https://localhost:7034/api/Workers");
            var clothings = await client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears");
            if (list != null)
            {
                foreach (var receipt in list)
                {
                    receipt.Worker = workers?.FirstOrDefault(w => w.Id == receipt.WorkerId)!;
                    receipt.Clothing = clothings?.FirstOrDefault(c => c.Id == receipt.ClothingId)!;
                }
                return list;
            }
            return null!;
        }
        public async Task Add(Receipt receipt)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PostAsJsonAsync("https://localhost:7034/api/Receipts", receipt);
            response.EnsureSuccessStatusCode();
        }
        public async Task Edit(Receipt receipt)
        {
            await ApiAuth.AuthorizeAsync(client);
            var response = await client.PutAsJsonAsync($"https://localhost:7034/api/Receipts/{receipt.Id}", receipt);
            response.EnsureSuccessStatusCode();
        }
        public async Task Delete(int id)
        {
            try
            {
                await ApiAuth.AuthorizeAsync(client);
                var response = await client.DeleteAsync($"https://localhost:7034/api/Receipts/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager
                .GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok);
                await box.ShowAsync();
            }
        }
        public async Task<Receipt?> getById(int id)
        {
            var response = await client.GetAsync($"https://localhost:7034/api/Receipts/{id}");
            if (!response.IsSuccessStatusCode) return null;
            var receipt = await response.Content.ReadFromJsonAsync<Receipt>();
            if (receipt != null)
            {
                var workers = await client.GetFromJsonAsync<List<Worker>>("https://localhost:7034/api/Workers");
                var clothings = await client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears");
                receipt.Worker = workers?.FirstOrDefault(w => w.Id == receipt.WorkerId)!;
                receipt.Clothing = clothings?.FirstOrDefault(c => c.Id == receipt.ClothingId)!;
            }
            return receipt;
        }
    }
}
