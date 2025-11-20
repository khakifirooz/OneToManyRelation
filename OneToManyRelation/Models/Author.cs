namespace OneToManyRelation.Models;

public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Family { get; set; }

    public List<Book> Books { get; set; }
    // Collection Navigation Property

}
