namespace DataObject
{
    /// <summary>Framework-neutral uploaded file (the controller converts IFormFile into this).</summary>
    public class UploadedFileDO
    {
        public string FileName { get; set; }
        public long Length { get; set; }
        public Stream Content { get; set; }
    }

    /// <summary>Plain success/failure outcome used by BAL write operations.</summary>
    public class CommonResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
    }
}
