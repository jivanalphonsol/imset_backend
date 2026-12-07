namespace DataObject.Errorlog
{
    public class ErrorLogDO
    {
        public string ControllerName { get; set; }
        public string FunctionName { get; set; }
        public string message { get; set; }
        public string StackTrace { get; set; }
        public string Error_Description { get; set; }
        public string UserName { get; set; }
    }
}
