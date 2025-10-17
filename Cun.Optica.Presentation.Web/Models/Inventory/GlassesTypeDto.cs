namespace Cun.Optica.Presentation.Web.Models.Inventory
{
    public class GlassesTypeDto
    {
        public int IdGlassesType { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Status { get; set; }
        public List<ProductImageDto>? Images { get; set; }
    }
}
