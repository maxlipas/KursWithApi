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
    public class IdReceiptToReceipt : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return null!;
            int id = (int)value;
            HttpClient client = new HttpClient();
            var receipts = client.GetFromJsonAsync<List<Receipt>>("https://localhost:7034/api/Receipts").GetAwaiter().GetResult();
            return receipts?.FirstOrDefault(r => r.Id == id)!;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
