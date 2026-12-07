namespace DataObject
{
    // Property names mirror the stored-procedure column names so getConvertedData<T> can map them.

    public class BlogDataDO
    {
        public string Blog_id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Imagepath { get; set; }
        public string MonthName { get; set; }
        public string Day { get; set; }
        public string Year { get; set; }
    }

    public class BlogSidebarDO
    {
        public string Blog_id { get; set; }
        public string Title { get; set; }
    }

    public class BlogDetailDO
    {
        public string Blog_id { get; set; }
        public string Tag_name { get; set; }
        public string Description { get; set; }
        public string Imagepath { get; set; }
    }

    public class SubBlogDataDO
    {
        public string Main_blog_id { get; set; }
        public string Blog_id { get; set; }
        public string Tag_Id { get; set; }
        public string Description { get; set; }
        public string Imagepath { get; set; }
    }

    /// <summary>Parameter bag for stored procedure Add_Blog_content (was AddContent.Addblogcontentparam).</summary>
    public class AddBlogContentParamDO
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Imagename_withextension { get; set; }
        public string Imagename_withoutextension { get; set; }
        public string Imageextension { get; set; }
        public string Imagepath { get; set; }
        public string Blog_id { get; set; }
        public string Main_blog_id { get; set; }
        public string Tag_Id { get; set; }
        public string Blog_HTML_Tag_id { get; set; }
        public string Blog_HTML_Tag_Description { get; set; }
    }

    // ---------------------------------------------------------------- requests (BAL input)

    public class BlogRequestDO
    {
        public int BlogId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public UploadedFileDO Image { get; set; }
    }

    public class SubBlogRequestDO
    {
        public int MainBlogId { get; set; }
        public string BlogId { get; set; }
        public string TagId { get; set; }
        public string Description { get; set; }
        public UploadedFileDO Image { get; set; }
    }

    public class BlogIdRequestDO
    {
        public int BlogId { get; set; }
    }

    public class SubBlogIdRequestDO
    {
        public int MainBlogId { get; set; }
    }

    // ---------------------------------------------------------------- responses

    public class BlogListResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public List<BlogDataDO> BlogList { get; set; } = new List<BlogDataDO>();
    }

    public class BlogSidebarResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public List<BlogSidebarDO> SidebarList { get; set; } = new List<BlogSidebarDO>();
    }

    public class BlogDetailResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public List<BlogDetailDO> BlogDetailList { get; set; } = new List<BlogDetailDO>();
    }

    public class SubBlogListResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public List<SubBlogDataDO> SubBlogList { get; set; } = new List<SubBlogDataDO>();
    }
}
