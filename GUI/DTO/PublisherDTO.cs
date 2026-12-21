using SajamKnjiga.Model;

namespace GUI.DTO
{
    // Po uzoru na VehicleDTO sa vežbi 8 (ValidationExample).
    // Služi samo za prikaz u tabeli, pa nema OnPropertyChanged.
    public class PublisherDTO
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string HeadAuthor { get; set; }

        public PublisherDTO(Publisher publisher, Author? headAuthor)
        {
            Id = publisher.Id;
            Code = publisher.Code;
            Name = publisher.Name;
            HeadAuthor = headAuthor == null ? string.Empty : headAuthor.FirstName + " " + headAuthor.LastName;
        }
    }
}
