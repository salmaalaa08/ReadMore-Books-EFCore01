namespace EFCore01
{
    internal class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Biography { get; set; }
        public DateTime DateofBirth { get; set; }

        public ICollection<Book> Books { get; set; }
        
    }
}