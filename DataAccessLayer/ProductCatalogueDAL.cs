using DataAccessLayer.Log;
using DataObject;
using Microsoft.Data.SqlClient;
using System.Xml.Linq;

namespace DataAccessLayer
{
    public class ProductCatalogueDAL
    {
        private const int SystemUserId = 1; // original hard-coded Created_By / Updated_By
        private const string Remark = "Error while returning data from stored procedure";

        string DBName = "bioxiaadmin";

       

        public List<ProductCatalogueDataDO> GetCatalogueList()
        {
            try
            {
                getConvertedData convert = new getConvertedData();
                // procedure name (including the "imsetroductcataloge" spelling) is the original one
                return convert.getdata<ProductCatalogueDataDO>(DataClass.getreaderFromSP("sp_imsetroductcataloge_getall"));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(ProductCatalogueDAL), nameof(GetCatalogueList), Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }

        public ProductCatalogueDataDO GetCatalogueById(int id)
        {
            try
            {
                getConvertedData convert = new getConvertedData();
                List<SqlParameter> p = new List<SqlParameter> { DataClass.GetParameter("@ProductCatalog_Id", id) };
                return convert.getdata<ProductCatalogueDataDO>(
                    DataClass.getreaderFromSPWithParm(p, "bioxiaadmin.sp_ProductCataloge_GetById")).FirstOrDefault();
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(ProductCatalogueDAL), nameof(GetCatalogueById), Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }

        /// <summary>id = 0 inserts; id &gt; 0 updates (null pdf values keep the existing file).</summary>
        public void SaveCatalogue(int id, string title, string description, string pdfFileName, string pdfFile)
        {
            try
            {
                List<SqlParameter> p = new List<SqlParameter>();
                if (id > 0)
                    p.Add(DataClass.GetParameter("@ProductCatalog_Id", id));
                p.Add(DataClass.GetParameter("@Title", title));
                p.Add(DataClass.GetParameter("@Description", string.IsNullOrWhiteSpace(description) ? DBNull.Value : description));
                p.Add(DataClass.GetParameter("@PdfFileName", (object)pdfFileName ?? DBNull.Value));
                p.Add(DataClass.GetParameter("@PdfFile", (object)pdfFile ?? DBNull.Value));
                p.Add(DataClass.GetParameter(id > 0 ? "@Updated_By" : "@Created_By", SystemUserId));

                DataClass.ExecuteNonQuery(id > 0 ? "bioxiaadmin.sp_ProductCataloge_Update" : "sp_imset_productcataloge_insert", p);
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(ProductCatalogueDAL), nameof(SaveCatalogue), Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }

        public List<ProductCataloguedownloadResponseDO> ProductCataloguedownload( ProductCataloguedownloadRequestDo DDL)
        {
            List<ProductCataloguedownloadResponseDO> listData = new List<ProductCataloguedownloadResponseDO>();

            try
            {
                getConvertedData getDataConvert = new getConvertedData();

                List<SqlParameter> mysqlParamList = new List<SqlParameter>();

                mysqlParamList.Add(DataClass.GetParameter("@name", DDL.name));
                mysqlParamList.Add(DataClass.GetParameter("@companyinstituteName", DDL.companyinstituteName));
                mysqlParamList.Add(DataClass.GetParameter("@emailid", DDL.emailid));
                mysqlParamList.Add(DataClass.GetParameter("@mobilenumber", DDL.mobilenumber));
                mysqlParamList.Add(DataClass.GetParameter("@city", DDL.city));
                mysqlParamList.Add(DataClass.GetParameter("@insertedby", DDL.insertedby));
                mysqlParamList.Add(DataClass.GetParameter("@source", DDL.source));

                listData = getDataConvert.getdata<ProductCataloguedownloadResponseDO>(DataClass.getreaderFromSPWithParm(mysqlParamList, "SP_Insert_ProductCatalog_Download"));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCataloguedownloadDAL", "ProductCataloguedownload", "ProductCataloguedownload",
                    ex.StackTrace, ex.Message);

                throw;
            }

            return listData;
        }

        public List<ProductCatalogdownloadgetDO> ProductCatalogdownloadget(ProductCatalogdownloadgetRequestDO request)
        {
            List<ProductCatalogdownloadgetDO> listdata = new List<ProductCatalogdownloadgetDO>();

            try
            {
                getConvertedData Getdataconvert = new getConvertedData();

                List<SqlParameter> mysqlParamList = new List<SqlParameter>();

                mysqlParamList.Add(new SqlParameter("@PageNumber", request.PageNumber));

                mysqlParamList.Add(new SqlParameter("@PageSize", request.PageSize));
                
                mysqlParamList.Add(new SqlParameter("@type", request.type));

                listdata = Getdataconvert.getdata<ProductCatalogdownloadgetDO>(
                    DataClass.getreaderFromSPWithParm(mysqlParamList,"SP_Get_ProductCatalog_Download_List"));
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog("ProductCatalogdownloadgetDAL", "ProductCatalogdownloadget", "Failed to get ProductCatalogdownloadget.", ex.StackTrace, ex.Message);
                throw;
            }

            return listdata;
        }
        public bool DeleteCatalogue(int id)
        {
            try
            {
                List<SqlParameter> p = new List<SqlParameter>
                {
                    DataClass.GetParameter("@ProductCatalog_Id", id),
                    DataClass.GetParameter("@Updated_By", SystemUserId)
                };
                object result = DataClass.ExecuteScalar("sp_ProductCataloge_Delete", p);
                return result != null && result != DBNull.Value && Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                LoggerDAL.FnStoreErrorLog(nameof(ProductCatalogueDAL), nameof(DeleteCatalogue), Remark, ex.StackTrace, ex.Message);
                throw;
            }
        }
    }
}
