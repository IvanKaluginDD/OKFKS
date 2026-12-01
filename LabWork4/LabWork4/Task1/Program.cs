using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

class Task51
{
    private static readonly HttpClient client = new HttpClient();

    static async Task Main()
    {
        string[] paths = { "/success", "/temporary", "/timeout", "/unavailable", "/bad-request" };

        foreach (var path in paths)
        {
            try { await client.GetAsync("http://localhost:8080/reset"); } catch { }
            await SendRequest(path);
        }
    }

    static async Task SendRequest(string url)
    {
        double[] delays = { 0.5, 1.0, 2.0 };
        int count = 0;
        string status = "Ошибка";

        for (int i = 1; i <= 4; i++)
        {
            count = i;
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            double nextWait = i < 4 ? delays[i - 1] : 0;

            try
            {
                var res = await client.GetAsync("http://localhost:8080" + url, cts.Token);
                int code = (int)res.StatusCode;

                Console.WriteLine($"Попытка {i}: код {code}");

                if (code == 200) { status = "Успех"; break; }
                if (code == 400 || code == 401 || code == 403 || code == 404) { status = "Стоп (4xx)"; break; }

                if (i < 4) await Task.Delay(TimeSpan.FromSeconds(nextWait));
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Попытка {i}: таймаут");
                status = "Таймаут";
                if (i < 4) await Task.Delay(TimeSpan.FromSeconds(nextWait));
            }
            catch (HttpRequestException)
            {
                Console.WriteLine($"Попытка {i}: нет сети");
                status = "Разрыв";
                if (i < 4) await Task.Delay(TimeSpan.FromSeconds(nextWait));
            }
        }

        Console.WriteLine($"Итог: {status}, всего попыток: {count}\n");
    }
}
