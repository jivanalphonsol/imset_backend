using DataAccessLayer.Log;
using DataObject;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
    /// <summary>All blog data access is stored procedure Add_Blog_content with a @Type switch (was Imset.Model.AddContent).</summary>
    public class BlogDAL
    {
        private const string BlogProc = "Add_Blog_content";
        private const string Remark = "Error while returning data from stored procedure";

        // ------------------------------------------------------------------ reads

        public List<BlogDataDO> GetBlogList() => Read<BlogDataDO>(nameof(GetBlogList), "GetBlogData");

        public List<BlogSidebarDO> GetBlogSidebar() => Read<BlogSidebarDO>(nameof(GetBlogSidebar), "GetBlogData");

        public List<SubBlogDataDO> GetSubBlogList() => Read<SubBlogDataDO>(nameof(GetSubBlogList), "subblogdata_Griddata");

        public List<BlogDetailDO> GetBlogDetail(int blogId) =>
            Read<BlogDetailDO>(nameof(GetBlogDetail), "GetblogTitleAndtag", DataClass.GetParameter("@Blog_id", blogId));

        // ------------------------------------------------------------------ writes (true = at least one row affected, as before)

        public bool InsertBlog(AddBlogContentParamDO param) => Write(nameof(InsertBlog), new List<SqlParameter>
        {
            DataClass.GetParameter("@type", param.Type),
            DataClass.GetParameter("@Blog_Image_path", param.Imagepath),
            DataClass.GetParameter("@Blog_image_name", param.Imagename_withoutextension),
            DataClass.GetParameter("@Blog_image_extension", param.Imageextension),
            DataClass.GetParameter("@Blog_title", param.Title),
            DataClass.GetParameter("@Blog_description", param.Description),
            DataClass.GetParameter("@Blog_id", 1)
        });

        /// <summary>Used for UpdateBlog, DeleteBlog and DeleteSubBlog (they differ only in @type).</summary>
        public bool UpdateBlog(AddBlogContentParamDO param) => Write(nameof(UpdateBlog), new List<SqlParameter>
        {
            DataClass.GetParameter("@type", param.Type),
            DataClass.GetParameter("@Blog_Image_path", param.Imagepath),
            DataClass.GetParameter("@Blog_image_name", param.Imagename_withoutextension),
            DataClass.GetParameter("@Blog_image_extension", param.Imageextension),
            DataClass.GetParameter("@Blog_title", param.Title),
            DataClass.GetParameter("@Blog_description", param.Description),
            DataClass.GetParameter("@Blog_id", param.Blog_id)
        });

        public bool UpdateSubBlog(AddBlogContentParamDO param) => Write(nameof(UpdateSubBlog), new List<SqlParameter>
        {
            DataClass.GetParameter("@type", param.Type),
            DataClass.GetParameter("@Blog_id", param.Blog_id),
            DataClass.GetParameter("@Main_Blog_id", param.Main_blog_id),
            DataClass.GetParameter("@Tag_id", param.Tag_Id),
            DataClass.GetParameter("@Tag_Description", param.Description),
            DataClass.GetParameter("@Blog_Image_path", param.Imagepath),
            DataClass.GetParameter("@Blog_image_name", param.Imagename_withoutextension),
            DataClass.GetParameter("@Blog_image_extension", param.Imageextension)
        });

        public bool InsertBlogHtmlTag(AddBlogContentParamDO param) => Write(nameof(InsertBlogHtmlTag), new List<SqlParameter>
        {
            DataClass.GetParameter("@type", param.Type),
            DataClass.GetParameter("@Blog_id", param.Blog_id),
            DataClass.GetParameter("@Tag_id", param.Blog_HTML_Tag_id),
            DataClass.GetParameter("@Tag_Description", param.Blog_HTML_Tag_Description),
            DataClass.GetParameter("@Blog_DD_Image_path", param.Imagepath),
            DataClass.GetParameter("@Blog_description", param.Blog_HTML_Tag_Description),
            DataClass.GetParameter("@Blog_DD_image_name", param.Imagename_withoutextension),
            // original quirk kept: the extension column receives the file name with extension
            DataClass.GetParameter("@Blog_DD_image_extension", param.Imagename_withextension)
        });

        // ------------------------------------------------------------------ helpers

        private List<T> Read<T>(string method, string type, params SqlParameter[] extra) where T : new()
        {
            try
            {
                getConvertedData convert = new getConvertedData();
                List<SqlParameter> p = new List<SqlParameter> { DataClass.GetParameter("@Type", type) };
                p.AddRange(extra);
                return convert.getdata<T>(DataClass.getreaderFromSPWithParm(p, BlogProc));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(BlogDAL), method, Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }

        private bool Write(string method, List<SqlParameter> p)
        {
            try
            {
                return DataClass.ExecuteNonQuery(BlogProc, p) != 0;
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(BlogDAL), method, Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }
    }
}
