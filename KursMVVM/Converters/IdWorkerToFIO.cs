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
    public class IdWorkerToFIO : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return "";
            int id = (int)value;
            HttpClient client = new HttpClient();
            var workers = client.GetFromJsonAsync<List<Worker>>("https://localhost:7034/api/Workers").GetAwaiter().GetResult();
            var worker = workers?.FirstOrDefault(w => w.Id == id);
            return worker?.FIO ?? "";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
