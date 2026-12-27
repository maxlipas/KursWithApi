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
    public class ClothingTypeToId : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return 0;
            string type = value.ToString()!;
            HttpClient client = new HttpClient();
            var clothings = client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears").GetAwaiter().GetResult();
            var clothing = clothings?.FirstOrDefault(c => c.Type == type);
            return clothing?.Id ?? 0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
