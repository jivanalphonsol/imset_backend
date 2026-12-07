namespace Imset.Models
{
    // multipart/form-data bodies (kept here because IFormFile is an ASP.NET type; the controller maps them to DataObject requests)

    public class BlogFormModel
    {
        public int BlogId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Image { get; set; }
    }

    public class SubBlogFormModel
    {
        public int MainBlogId { get; set; }
        public string BlogId { get; set; }
        public string TagId { get; set; }
        public string Description { get; set; }
        public IFormFile Image { get; set; }
    }

    public class ProductCatalogueFormModel
    {
        public int ProductCatalogId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public IFormFile Pdf { get; set; }
    }
}
