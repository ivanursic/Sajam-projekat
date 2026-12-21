using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Za sada služi samo za izbor autora u formi za knjigu
    public class AuthorDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public AuthorDTO(Author author)
        {
            Id = author.Id;
            FullName = author.FirstName + " " + author.LastName;
        }
    }
}
