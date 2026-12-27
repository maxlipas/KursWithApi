using Avalonia.Controls;
using Avalonia.Interactivity;
using KursMVVM.Models;
using KursMVVM.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Net.Http.Json;

namespace KursMVVM
{
    public partial class WorkerWindow : Window
    {
        public Worker Worker { get; private set; }
        public ObservableCollection<Workshop> WorkshopList { get; set; }
        public WorkerWindow(Worker worker)
        {
            InitializeComponent();
            Worker = worker;
            HttpClient client = new HttpClient();
            var workshops = client.GetFromJsonAsync<List<Workshop>>("https://localhost:7034/api/Workshops").GetAwaiter().GetResult()!;
            WorkshopList = new ObservableCollection<Workshop>(workshops);
            DataContext = this;
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            Worker.FIO = FIOBox.Text;
            Worker.Position = PositionBox.Text;
            Worker.Discount = DiscountBox.Value ?? 0;
            if (WorkshopCombo.SelectedItem is Workshop ws)
            {
                Worker.WorkshopId = ws.Id;
            }
            Close(Worker);
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close(null);
        }
    }
}
