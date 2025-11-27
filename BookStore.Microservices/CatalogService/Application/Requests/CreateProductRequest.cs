public record CreateProductRequest(string Title, string? Description, decimal Price, Guid CategoryId, int InitialQuantity);
