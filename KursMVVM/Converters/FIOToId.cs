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
    public class FIOToId : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null) return 0;
            string fio = value.ToString()!;
            HttpClient client = new HttpClient();
            var workers = client.GetFromJsonAsync<List<Worker>>("https://localhost:7034/api/Workers").GetAwaiter().GetResult();
            var worker = workers?.FirstOrDefault(w => w.FIO == fio);
            return worker?.Id ?? 0;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return null;
        }
    }
}
