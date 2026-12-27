using Avalonia.Controls;
using Avalonia.Interactivity;
using KursMVVM.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;

namespace KursMVVM
{
    public partial class ReceiptWindow : Window
    {
        public Receipt Receipt { get; private set; }
        public ObservableCollection<Worker> WorkerList { get; set; }
        public ObservableCollection<SpecialClothing> ClothingList { get; set; }
        public ReceiptWindow(Receipt receipt)
        {
            InitializeComponent();
            Receipt = receipt;
            if (Receipt.DateReceived == default)
                Receipt.DateReceived = DateTime.Now;
            HttpClient client = new HttpClient();
            var workers = client.GetFromJsonAsync<List<Worker>>("https://localhost:7034/api/Workers").GetAwaiter().GetResult()!;
            var clothings = client.GetFromJsonAsync<List<SpecialClothing>>("https://localhost:7034/api/Workwears").GetAwaiter().GetResult()!;
            WorkerList = new ObservableCollection<Worker>(workers);
            ClothingList = new ObservableCollection<SpecialClothing>(clothings);
            DataContext = this;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (WorkerCombo.SelectedItem is Worker w)
                Receipt.WorkerId = w.Id;
            if (ClothingCombo.SelectedItem is SpecialClothing c)
                Receipt.ClothingId = c.Id;
            Receipt.DateReceived = DatePicker.SelectedDate?.DateTime ?? DateTime.Now;
            Receipt.Signature = SignatureBox.Text;
            Close(Receipt);
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close(null);
        }
    }
}
