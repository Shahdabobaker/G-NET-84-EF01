using G_NET_84_EF01;
using Microsoft.EntityFrameworkCore;
namespace G_NET_84_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Requirement 1
            Console.WriteLine("ReadMore Books - EF Core Console Application");
            #endregion


            #region Requirement 6
            using var context = new BookstoreContext();

            Console.WriteLine($"Database: {context.Database.GetDbConnection().Database}");
            Console.WriteLine($"Can connect: {context.Database.CanConnect()}");
            Console.WriteLine();

            foreach (var entity in context.Model.GetEntityTypes())
            {
                Console.WriteLine($"Table: {entity.GetTableName()}");
                foreach (var property in entity.GetProperties())
                {
                    string nullability = property.IsNullable ? "NULL" : "NOT NULL";
                    string key = property.IsPrimaryKey() ? "  [PK]" : "";
                    Console.WriteLine($"   {property.Name} ({property.GetColumnType()}) {nullability}{key}");
                }
                Console.WriteLine();
            }
            #endregion
        }
    }

    #region Requirement 2
    // No Data Annotations and no Fluent API anywhere in this project.
    // Keys, nullability, column types and relationships are decided by EF Core conventions.
    #endregion

    #region Requirement 4
    public class Book
    {
        public int BookId { get; set; }                 
        public string Title { get; set; } = null!;       
        public string ISBN { get; set; } = null!;        
        public decimal Price { get; set; }               
        public int NumberOfPages { get; set; }         
        public int PublicationYear { get; set; }        
        public bool IsInStock { get; set; }    
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }

    public class Author
    {
        public int AuthorId { get; set; }                
        public string FirstName { get; set; } = null!;   
        public string LastName { get; set; } = null!;   
        public string Email { get; set; } = null!;     
        public string? Biography { get; set; }           
        public DateTime DateOfBirth { get; set; }        

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }

    public class Category
    {
        public int CategoryId { get; set; }              
        public string Name { get; set; } = null!;        
        public string Description { get; set; } = null!; 
        public bool IsActive { get; set; }               

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
    #endregion
}

#region Requirement 5
public class BookstoreContext : DbContext
{
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Author> Authors { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;

    #region Requirement 3: Use SQL Server as the database provider
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=.;Database=ReadMoreBooksDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }
    #endregion
}
#endregion
