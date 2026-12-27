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
    public class IdWorkshopToName : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return "";
            int id = (int)value;
            HttpClient client = new HttpClient();
            var workshops = client.GetFromJsonAsync<List<Workshop>>("https://localhost:7034/api/Workshops").GetAwaiter().GetResult();
            var ws = workshops?.FirstOrDefault(w => w.Id == id);
            return ws?.Name ?? "";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
