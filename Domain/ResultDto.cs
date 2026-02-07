using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ACT.Domain
{
    public class ResultDto
    {
        public ResultDto()
        {

        }
        public ResultDto(int codeError, string messageError)
        {
            Error = new(codeError, messageError);
        }

        public List<ErrorDto> Errors { get; set; }
        public ErrorDto Error { get; set; }
        public int ErrorCode { get; set; }

    }
}
