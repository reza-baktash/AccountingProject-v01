namespace ACT.Domain
{
    public class ErrorDto
    {
        public ErrorDto()
        {

        }
        public ErrorDto(int code, string message)
        {
            Code = code;
            Message = message;
        }
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string Redirect { get; set; }
        public bool ResetForm { get; set; }
    }
}
