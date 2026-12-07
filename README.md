# Imset API

IMSET (ASP.NET Web Forms: `.aspx` + `.aspx.cs` + `Model/*.cs`) re-structured as an ASP.NET Core 8 Web API that follows the
Health_360 backend conventions. The original IMSET project is untouched.

```
ImsetAPI            Controllers, Filters ([ValidateToken]), Program.cs        (like LIMS)
BusinessAccessLayer  [Feature]BAL classes - business rules, JWT, uploads
DataAccessLayer      [Feature]DAL classes - SQL Server stored procedures via DataClass
DataObject           [Feature]DO files - request/response models, ApiResponse<T>
```

Each feature is one slice with matching names: `LeadController -> LeadBAL -> LeadDAL -> LeadDO`.
BALs/DALs are created with `new` (no DI), responses carry `Success / StatusCode / Message`, failures go through
`BaseApiController.HandleFailureResponse<T>`, and every DAL/BAL/controller catch block calls
`LoggerDAL.FnStoreErrorLog(...)`.

Differences from Health_360, on purpose: no RSA+AES request encryption; SQL Server (`Microsoft.Data.SqlClient`) instead of MySQL;
`LoggerDAL` writes daily `ErrorFile/ErrorFile_dd_MM_yyyy.txt` files (as IMSET did) instead of calling `sp_store_error_log`;
`[ValidateToken]` stores the admin user name in `HttpContext.Items["UserName"]` (IMSET has no user id).

## Mapping from IMSET

| IMSET | Imset |
|---|---|
| `Login.aspx`, `Logout.aspx`, `Model/Login.cs` | `LoginController` / `LoginBAL` / `LoginDAL` / `LoginDO` |
| `Contact.aspx`, `Index.aspx` (enquiry), `Home/Services/Site1` (quotation), `ViewLeadgeneration.aspx`, `Model/GenerateLead.cs` | `LeadController` / `LeadBAL` / `LeadDAL` / `LeadDO` |
| `Blog.aspx`, `DBlog.aspx`, `Addblog.aspx`, `Model/AddContent.cs` | `BlogController` / `BlogBAL` / `BlogDAL` / `BlogDO` |
| `Add/ViewProductCatalogue.aspx`, `Model/ProductCatalogue.cs`, catalogue list on `Index.aspx` | `ProductCatalogueController` / `...BAL` / `...DAL` / `...DO` |
| quotation dropdowns (repeated in Home, Services, Site1), blog tag dropdown | `DropdownController` / `DropdownBAL` / `DropdownDAL` / `DropdownDO` |
| `Model/Connection.cs` | `DataClass` + `AppConfig` |
| `Model/CommonUtilities.cs` | `LoggerDAL` (error log), `CommonUtilities` (email check) |
| `Global.asax.cs` `Application_Error` | `UseExceptionHandler` in `Program.cs` |
| `Session["UserName"]` checks | `[ValidateToken]` + JWT |

## Endpoints

Public
- `POST api/Lead/SubmitContactLead | SubmitQuickLead | SubmitQuotationLead`
- `GET  api/Dropdown/GetEquipmentTypes | GetBuyTypes | GetQuantities`
- `GET  api/Blog/GetBlogList | GetBlogSidebar | GetBlogDetail?blogId=`
- `GET  api/ProductCatalogue/GetCatalogueList | DownloadCatalogue?fileName=`
- `POST api/Auth/Login` -> `{ token }`

Admin (`Authorization: Bearer <token>`)
- `POST api/Auth/Logout`, `GET api/Auth/GetCurrentUser`
- `GET  api/Lead/GetContactLeads | GetQuotationLeads?pageNumber=&pageSize= | ExportContactLeads | ExportQuotationLeads`
- `GET  api/Dropdown/GetBlogTags`, `GET api/Blog/GetSubBlogList`
- `POST api/Blog/AddBlog | UpdateBlog | AddBlogTag | UpdateSubBlog` (multipart form), `POST api/Blog/DeleteBlog | DeleteSubBlog` (JSON)
- `GET  api/ProductCatalogue/GetCatalogueById?productCatalogId=`
- `POST api/ProductCatalogue/SaveCatalogue` (multipart; `ProductCatalogId` 0 = add, >0 = update), `POST api/ProductCatalogue/DeleteCatalogue`

## Run

```bash
dotnet build Imset.sln
dotnet run --project ImsetAPI/ImsetAPI.csproj      # Swagger UI at /swagger in Development
```

`ImsetAPI/appsettings.json` holds `ConnectionStrings:Sqlconnection` and `JwtSettings:Key` (32+ chars). Keep the file out of source
control or override with environment variables `ConnectionStrings__Sqlconnection` / `JwtSettings__Key`.

## Not converted

Presentation-only IMSET pages (product/gallery/FAQ `.aspx`, master pages, CSS/images, sitemap) have no API equivalent and stay in IMSET.
