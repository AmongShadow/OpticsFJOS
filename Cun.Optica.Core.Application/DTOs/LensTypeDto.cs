namespace Cun.Optica.Core.Application.DTOs
{
    public class LensTypeDto
    {
        public int IdLensType { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Status { get; set; }
        public List<ProductImageDto>? Images { get; set; }
    }
}
