using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace LabWork7
{
    public class UserEvent
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Desc { get; set; }
    }

    public static class EventStorage
    {
        public static BindingList<UserEvent> Events { get; } = new BindingList<UserEvent>();
    }

    public class Automation
    {
        public void Message(string text)
        {
            MessageBox.Show(text, "Info");
        }

        public void CreateEvent(string title, string dateStr, string desc)
        {
            if (DateTime.TryParse(dateStr, out DateTime parsedDate))
            {
                var ev = new UserEvent { Title = title, Date = parsedDate, Desc = desc };
                Application.Current.Dispatcher.Invoke(() => EventStorage.Events.Add(ev));
            }
        }

        public void DeleteEvent(string title)
        {
            var target = EventStorage.Events.FirstOrDefault(e => e.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            if (target != null)
            {
                Application.Current.Dispatcher.Invoke(() => EventStorage.Events.Remove(target));
            }
        }
    }

    public class ScriptingHost
    {
        private ScriptOptions opts;

        public ScriptingHost()
        {
            opts = ScriptOptions.Default
                .WithReferences(AppDomain.CurrentDomain.GetAssemblies())
                .WithImports("System", "System.Collections.Generic", "System.Linq");
        }

        public async Task ExecuteAsync(string code)
        {
            try
            {
                await CSharpScript.EvaluateAsync(code, opts, new Automation());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        public async Task Run()
        {
            while (true)
            {
                using (var server = new NamedPipeServerStream("mypipe", PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous))
                {
                    await Task.Factory.FromAsync(server.BeginWaitForConnection, server.EndWaitForConnection, null);
                    using (var reader = new StreamReader(server, Encoding.UTF8))
                    {
                        string code = await reader.ReadToEndAsync();
                        if (!string.IsNullOrWhiteSpace(code))
                        {
                            await ExecuteAsync(code);
                        }
                    }
                }
            }
        }
    }

    public partial class MainWindow : Window
    {
        private ScriptingHost host;

        public MainWindow()
        {
            InitializeComponent();
            host = new ScriptingHost();
            dgvEvents.ItemsSource = EventStorage.Events;
            Task.Run(() => host.Run());
        }

        private async void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            await host.ExecuteAsync(txtScript.Text);
        }

        private async void btnLoadFile_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog { Filter = "TXT|*.txt" };
            if (dlg.ShowDialog() == true)
            {
                await host.ExecuteAsync(File.ReadAllText(dlg.FileName));
            }
        }
    }
}