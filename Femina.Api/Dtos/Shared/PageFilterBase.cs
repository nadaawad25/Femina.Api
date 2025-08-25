namespace Femina.Api.Dtos.Shared
{
    public class PageFilterBase
    {
        public int Page {  get; set; }
        public int PageSize { get; set; }
        public int Dir {  get; set; }
        public int Sort { get; set; }
        public string Search { get; set;  }
    }
}
