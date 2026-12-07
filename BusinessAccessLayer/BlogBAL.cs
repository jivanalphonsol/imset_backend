using BusinessAccessLayer.Helpers;
using DataAccessLayer;
using DataAccessLayer.Log;
using DataObject;

namespace BusinessAccessLayer
{
    /// <summary>Rules from Blog.aspx, DBlog.aspx and Addblog.aspx.</summary>
    public class BlogBAL
    {
        BlogDAL blogdal = new BlogDAL();

        private const string ImageFolder = "Blogimage";
        private const string ImageTagId = "9"; // tag id 9 = image tag (Addblog.aspx ddlhtmltag_SelectedIndexChanged)
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg" };

        private static string Err(string method, Exception ex)
        {
            LoggerDAL.FnStoreErrorLog("BlogBAL", method, "Error while returning data from Business Layer", ex.StackTrace, ex.Message);
            return "An error occurred.";
        }

        // ------------------------------------------------------------ public reads

        public BlogListResponseDO GetBlogList()
        {
            var r = new BlogListResponseDO();
            try
            {
                r.BlogList = blogdal.GetBlogList();
                r.Success = true; r.StatusCode = 200; r.Message = "Blog list fetched successfully";
            }
            catch (Exception ex) { r.StatusCode = 500; r.Message = Err(nameof(GetBlogList), ex); }
            return r;
        }

        public BlogSidebarResponseDO GetBlogSidebar()
        {
            var r = new BlogSidebarResponseDO();
            try
            {
                r.SidebarList = blogdal.GetBlogSidebar();
                r.Success = true; r.StatusCode = 200; r.Message = "Blog sidebar fetched successfully";
            }
            catch (Exception ex) { r.StatusCode = 500; r.Message = Err(nameof(GetBlogSidebar), ex); }
            return r;
        }

        public BlogDetailResponseDO GetBlogDetail(int blogId)
        {
            var r = new BlogDetailResponseDO();
            try
            {
                r.BlogDetailList = blogdal.GetBlogDetail(blogId);
                r.Success = true; r.StatusCode = 200; r.Message = "Blog detail fetched successfully";
            }
            catch (Exception ex) { r.StatusCode = 500; r.Message = Err(nameof(GetBlogDetail), ex); }
            return r;
        }

        public SubBlogListResponseDO GetSubBlogList()
        {
            var r = new SubBlogListResponseDO();
            try
            {
                r.SubBlogList = blogdal.GetSubBlogList();
                r.Success = true; r.StatusCode = 200; r.Message = "Sub blog list fetched successfully";
            }
            catch (Exception ex) { r.StatusCode = 500; r.Message = Err(nameof(GetSubBlogList), ex); }
            return r;
        }

        // ------------------------------------------------------------ main blog

        public async Task<CommonResponseDO> AddBlog(BlogRequestDO input)
        {
            try
            {
                if (input == null || input.Image == null || input.Image.Length == 0) return Bad("Please Upload Image");
                if (string.IsNullOrWhiteSpace(input.Title)) return Bad("Please Enter Title");
                if (string.IsNullOrWhiteSpace(input.Description)) return Bad("Please Enter Description");

                var image = await SaveImageAsync(input.Image);
                if (image == null) return Bad("Only image files are allowed.");

                var param = new AddBlogContentParamDO
                {
                    Type = "AddData",
                    Title = input.Title.Trim(),
                    Description = input.Description.Trim(),
                    Imagename_withextension = image.NameWithExtension,
                    Imagename_withoutextension = image.NameWithoutExtension,
                    Imageextension = image.Extension,
                    Imagepath = image.Path
                };
                return ToResult(blogdal.InsertBlog(param), "Blog added successfully.");
            }
            catch (Exception ex) { return Fail(Err(nameof(AddBlog), ex)); }
        }

        public async Task<CommonResponseDO> UpdateBlog(BlogRequestDO input)
        {
            try
            {
                if (input == null || input.BlogId <= 0) return Bad("Invalid blog id.");
                if (string.IsNullOrWhiteSpace(input.Title)) return Bad("Please Enter Title");
                if (string.IsNullOrWhiteSpace(input.Description)) return Bad("Please Enter Description");

                var image = await SaveImageAsync(input.Image);
                if (input.Image != null && input.Image.Length > 0 && image == null) return Bad("Only image files are allowed.");

                var param = new AddBlogContentParamDO
                {
                    Type = "UpdateBlog",
                    Blog_id = input.BlogId.ToString(),
                    Title = input.Title,
                    Description = input.Description,
                    Imagename_withextension = image?.NameWithExtension ?? "",
                    Imageextension = image?.Extension ?? "",
                    Imagename_withoutextension = image?.NameWithoutExtension ?? "",
                    Imagepath = image?.Path ?? ""
                };
                return ToResult(blogdal.UpdateBlog(param), "Blog updated successfully.");
            }
            catch (Exception ex) { return Fail(Err(nameof(UpdateBlog), ex)); }
        }

        public CommonResponseDO DeleteBlog(int blogId)
        {
            try
            {
                if (blogId <= 0) return Bad("Invalid blog id.");
                return ToResult(blogdal.UpdateBlog(new AddBlogContentParamDO { Type = "DeleteBlog", Blog_id = blogId.ToString() }), "Blog deleted successfully.");
            }
            catch (Exception ex) { return Fail(Err(nameof(DeleteBlog), ex)); }
        }

        // ------------------------------------------------------------ sub blog / html tags

        public async Task<CommonResponseDO> AddBlogTag(SubBlogRequestDO input)
        {
            try
            {
                if (input == null || string.IsNullOrWhiteSpace(input.BlogId)) return Bad("Blog id is required.");
                if (string.IsNullOrWhiteSpace(input.TagId) || input.TagId == "0") return Bad("Please select a tag.");
                if (input.TagId == ImageTagId && (input.Image == null || input.Image.Length == 0)) return Bad("Please Upload Image");

                var image = await SaveImageAsync(input.Image);
                if (input.Image != null && input.Image.Length > 0 && image == null) return Bad("Only image files are allowed.");

                var param = new AddBlogContentParamDO
                {
                    Type = "AddBlogTags",
                    Blog_id = input.BlogId,
                    Blog_HTML_Tag_id = input.TagId,
                    Blog_HTML_Tag_Description = input.Description,
                    Imagename_withextension = image?.NameWithExtension ?? "",
                    Imagename_withoutextension = image?.NameWithoutExtension ?? "",
                    Imageextension = image?.Extension ?? "",
                    Imagepath = image?.Path ?? ""
                };
                return ToResult(blogdal.InsertBlogHtmlTag(param), "Blog tag added successfully.");
            }
            catch (Exception ex) { return Fail(Err(nameof(AddBlogTag), ex)); }
        }

        public async Task<CommonResponseDO> UpdateSubBlog(SubBlogRequestDO input)
        {
            try
            {
                if (input == null || input.MainBlogId <= 0) return Bad("Invalid sub blog id.");

                var image = await SaveImageAsync(input.Image);
                if (input.Image != null && input.Image.Length > 0 && image == null) return Bad("Only image files are allowed.");

                var param = new AddBlogContentParamDO
                {
                    Type = "UpdateSubBlog",
                    Main_blog_id = input.MainBlogId.ToString(),
                    Blog_id = input.BlogId,
                    Description = input.Description,
                    Tag_Id = input.TagId,
                    Imagename_withextension = image?.NameWithExtension ?? "",
                    Imageextension = image?.Extension ?? "",
                    Imagename_withoutextension = image?.NameWithoutExtension ?? "",
                    Imagepath = image?.Path ?? ""
                };
                return ToResult(blogdal.UpdateSubBlog(param), "Sub blog updated successfully.");
            }
            catch (Exception ex) { return Fail(Err(nameof(UpdateSubBlog), ex)); }
        }

        public CommonResponseDO DeleteSubBlog(int mainBlogId)
        {
            try
            {
                if (mainBlogId <= 0) return Bad("Invalid sub blog id.");
                return ToResult(blogdal.UpdateBlog(new AddBlogContentParamDO { Type = "DeleteSubBlog", Blog_id = mainBlogId.ToString() }), "Sub blog deleted successfully.");
            }
            catch (Exception ex) { return Fail(Err(nameof(DeleteSubBlog), ex)); }
        }

        // ------------------------------------------------------------ helpers

        private sealed class SavedImage
        {
            public string NameWithExtension, NameWithoutExtension, Extension, Path;
        }

        /// <summary>Returns null when no file was supplied or its extension is not an allowed image type.</summary>
        private static async Task<SavedImage> SaveImageAsync(UploadedFileDO file)
        {
            if (file == null || file.Length == 0 || string.IsNullOrWhiteSpace(file.FileName)) return null;

            string name = Path.GetFileName(file.FileName);
            string ext = Path.GetExtension(name);
            if (!AllowedImageExtensions.Contains(ext, StringComparer.OrdinalIgnoreCase)) return null;

            string relative = await FileStorageHelper.SaveAsync(ImageFolder, name, file.Content);
            return new SavedImage
            {
                NameWithExtension = name,
                NameWithoutExtension = Path.GetFileNameWithoutExtension(name),
                Extension = ext,
                Path = relative
            };
        }

        private static CommonResponseDO Bad(string m) => new CommonResponseDO { Success = false, StatusCode = 400, Message = m };
        private static CommonResponseDO Fail(string m) => new CommonResponseDO { Success = false, StatusCode = 500, Message = m };
        private static CommonResponseDO ToResult(bool ok, string successMessage) =>
            ok ? new CommonResponseDO { Success = true, StatusCode = 200, Message = successMessage }
               : new CommonResponseDO { Success = false, StatusCode = 500, Message = "Fail" };
    }
}
