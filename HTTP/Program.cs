////1.

//using System;
//using System.Collections.Generic;
//using System.Net.Http;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//class Currency
//{
//    public string cc { get; set; }
//    public decimal rate { get; set; }
//}

//class Program
//{
//    static async Task Main()
//    {
//        HttpClient client = new HttpClient();

//        string url =
//            "https://bank.gov.ua/NBUStatService/v1/statdirectory/exchange?json";

//        string json = await client.GetStringAsync(url);

//        List<Currency> list =
//            JsonSerializer.Deserialize<List<Currency>>(json);

//        Console.WriteLine("Currency\tRate");

//        foreach (Currency c in list)
//        {
//            Console.WriteLine(c.cc + "\t\t" + c.rate);
//        }

//        Console.Write("\nEnter currency: ");

//        string code = Console.ReadLine().ToUpper();

//        foreach (Currency c in list)
//        {
//            if (c.cc == code)
//            {
//                Console.WriteLine(
//                    "100 " + code + " = " + (c.rate * 100) + " UAH"
//                );
//            }
//        }
//    }
//}

////2.

//using System;
//using System.IO;
//using System.Net.Http;
//using System.Text.Json;
//using System.Threading;

//class Fact
//{
//    public string fact { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        while (true)
//        {
//            try
//            {
//                HttpClient client = new HttpClient();

//                string json =
//                    client.GetStringAsync("https://catfact.ninja/fact").Result;

//                Fact fact =
//                    JsonSerializer.Deserialize<Fact>(json);

//                string text =
//                    DateTime.Now + " - " + fact.fact;

//                Console.WriteLine(text);

//                File.AppendAllText("history.txt", text + "\n");

//                break;
//            }
//            catch
//            {
//                Console.WriteLine(
//                    "Сброс через 5 сек"
//                );

//                Thread.Sleep(5000);
//            }
//        }
//    }
//}

////3.

//using System;
//using System.Net.Http;
//using System.Text;
//using System.Text.Json;
//using System.Threading.Tasks;

//class Post
//{
//    public int userId { get; set; }
//    public string title { get; set; }
//    public string body { get; set; }
//}

//class Program
//{
//    static async Task Main()
//    {
//        Console.Write("UserId: ");
//        int userId = int.Parse(Console.ReadLine());

//        Console.Write("Title: ");
//        string title = Console.ReadLine();

//        Console.Write("Body: ");
//        string body = Console.ReadLine();

//        Post post = new Post();

//        post.userId = userId;
//        post.title = title;
//        post.body = body;

//        string json =
//            JsonSerializer.Serialize(post);

//        HttpClient client = new HttpClient();

//        StringContent content =
//            new StringContent(
//                json,
//                Encoding.UTF8,
//                "application/json"
//            );

//        HttpResponseMessage response =
//            await client.PostAsync(
//                "https://jsonplaceholder.typicode.com/posts",
//                content
//            );

//        string result =
//            await response.Content.ReadAsStringAsync();

//        Console.WriteLine("Status: " + response.StatusCode);

//        Console.WriteLine(result);
//    }
//}

////4.

//using System;
//using System.Net.Http;
//using System.Threading.Tasks;

//class Program
//{
//    static async Task Main()
//    {
//        HttpClient client = new HttpClient();

//        client.DefaultRequestHeaders.Add(
//            "Authorization",
//            "Bearer 123456"
//        );

//        client.DefaultRequestHeaders.Add(
//            "X-Student-ID",
//            "Ivanov"
//        );

//        client.DefaultRequestHeaders.Add(
//            "User-Agent",
//            "MyProgram"
//        );

//        string result =
//            await client.GetStringAsync(
//                "https://httpbin.org/headers"
//            );

//        string[] lines = result.Split(',');

//        foreach (string line in lines)
//        {
//            if (
//                line.Contains("Authorization") ||
//                line.Contains("X-Student-ID") ||
//                line.Contains("User-Agent")
//            )
//            {
//                Console.ForegroundColor = ConsoleColor.Green;
//            }
//            else
//            {
//                Console.ForegroundColor = ConsoleColor.White;
//            }

//            Console.WriteLine(line);
//        }

//        Console.ResetColor();
//    }
//}

////5.

//using System;
//using System.IO;
//using System.Net.Http;
//using System.Threading.Tasks;

//class Program
//{
//    static async Task Main()
//    {
//        Console.Write("URL: ");

//        string url = Console.ReadLine();

//        HttpClient client = new HttpClient();

//        HttpResponseMessage response =
//            await client.GetAsync(
//                url,
//                HttpCompletionOption.ResponseHeadersRead
//            );

//        string type =
//            response.Content.Headers.ContentType.MediaType;

//        if (type.StartsWith("image/"))
//        {
//            Stream netStream =
//                await response.Content.ReadAsStreamAsync();

//            FileStream file =
//                new FileStream(
//                    "image.jpg",
//                    FileMode.Create
//                );

//            byte[] buffer = new byte[1024];

//            int count;

//            while (
//                (count = netStream.Read(buffer, 0, buffer.Length)) > 0
//            )
//            {
//                file.Write(buffer, 0, count);
//            }

//            file.Close();

//            FileInfo info = new FileInfo("image.jpg");

//            Console.WriteLine(
//                "Downloaded: " +
//                (info.Length / 1024.0 / 1024.0) +
//                " MB"
//            );
//        }
//        else
//        {
//            Console.WriteLine("Not image");
//        }
//    }
//}



