using System;

namespace Coengineer.Portal.Shared
{
    public class Paging : IPaging
    {
        private readonly int _page;
        private readonly int _pageSize;
        public Paging() { }

        public Paging(int page, int pageSize)
        {
            _page = page;
            _pageSize = pageSize;
        }
        public int Page => Math.Max(0, _page);
        public int PageSize => _pageSize <= 0 ? ApiConstants.MaximumPageSize : _pageSize;

        public string ToParameterString(string endpoint)
        {
            return $"{endpoint}?page={ Page }&pageSize={ PageSize }";
        }
    }
}
