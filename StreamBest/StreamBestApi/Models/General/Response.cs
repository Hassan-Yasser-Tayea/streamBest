namespace StreamBestApi.DTOs.Responses
{
    public class Response
    {
        public string Message { get; set; }
        public bool Success { get; set; } = false;
        public object Data { get; set; }
    }
}
