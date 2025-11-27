namespace CatalogService.Application.Requests
{
    public class CreateReviewRequest
    {
        public int ProductId { get; set; }
        public string ReviewerName { get; set; }
        public string Content { get; set; }
        public int Rating { get; set; }
    }
}
