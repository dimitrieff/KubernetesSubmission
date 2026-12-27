namespace kub_ex1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string randomString = Guid.NewGuid().ToString();

            while (true)
            {
                Console.WriteLine($"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fffZ}: {randomString}");

                await Task.Delay(TimeSpan.FromSeconds(5));
            }

            
        }
    }
}
