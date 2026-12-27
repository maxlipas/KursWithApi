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
    public class IdClothingToType : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return "";
            int id = (int)value;
            HttpClient client = new HttpClient();
            var clothings = client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears").GetAwaiter().GetResult();
            var c = clothings?.FirstOrDefault(x => x.Id == id);
            return c?.Type ?? "";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
