namespace OnionVb02.WebApi.RequestModels.Books
{
    public class CreateBookRequestModel
    {
        public string Title { get; set; }
        public string Isbn { get; set; }
        public System.DateTime? PublishDate { get; set; }
        public int? AuthorId { get; set; }
        public int? CategoryId { get; set; }
        public int? TagId { get; set; }
    }
}
