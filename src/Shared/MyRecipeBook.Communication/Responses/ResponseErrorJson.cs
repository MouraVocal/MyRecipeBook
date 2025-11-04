namespace MyRecipeBook.Communication.Responses
{
    public class ResponseErrorJson
    {
        public IList<String> ErrorsMessagesList { get; set; }

        public ResponseErrorJson(IList<string> errorsMessagesList)
        {
            ErrorsMessagesList = errorsMessagesList;
        }

        public ResponseErrorJson(string error)
        {
            ErrorsMessagesList = [error];
        }
    }
}
