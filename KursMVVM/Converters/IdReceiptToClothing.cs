using Avalonia.Data.Converters;
using KursMVVM.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;

namespace KursMVVM.Converters
{
    public class IdReceiptToClothing : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return "";
            int id = (int)value;
            HttpClient client = new HttpClient();
            var receipts = client.GetFromJsonAsync<List<Receipt>>("https://localhost:7034/api/Receipts").GetAwaiter().GetResult();
            var receipt = receipts?.FirstOrDefault(r => r.Id == id);
            if (receipt == null) return "";
            var clothings = client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears").GetAwaiter().GetResult();
            var clothing = clothings?.FirstOrDefault(c => c.Id == receipt.ClothingId);
            return clothing?.Type ?? "";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
