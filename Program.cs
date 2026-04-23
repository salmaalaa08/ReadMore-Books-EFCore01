namespace EFCore01
{
    class Program
    {
        static void Main()
        {
            using var context = new BooksContext();

            bool dbExists = context.Database.CanConnect();
            Console.WriteLine($"Database connected: {dbExists}");
            // Database connected: True
        }
    }
}