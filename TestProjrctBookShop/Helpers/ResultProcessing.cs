namespace TestProjrctBookShop.Helpers
{
    public class ResultProcessing<GetData> where GetData : class
    {
        public string Message { get; set; }
        public bool IsSccess { get; set; }
        public GetData Data { get; set; }
    }
}
