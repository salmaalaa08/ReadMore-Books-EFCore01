namespace EFCore01
{
    internal class Category
    {
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsAvtice { get; set; } = false;

         public ICollection<Book> Books { get; set; }

    }
}