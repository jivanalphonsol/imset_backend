namespace DataObject
{
    /// <summary>Id / display text pair (was AddContent.CommonDO). Property names match the SP columns.</summary>
    public class DropdownDO
    {
        public string Id { get; set; }
        public string DisplayText { get; set; }
    }

    public class DropdownResponseDO
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public List<DropdownDO> Items { get; set; } = new List<DropdownDO>();
    }
}
