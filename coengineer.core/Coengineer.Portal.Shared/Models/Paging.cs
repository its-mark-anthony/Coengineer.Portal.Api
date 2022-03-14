using System;

namespace Coengineer.Portal.Shared
{
    public class Paging : IPaging
    {
        private int _page;
        private int _pageSize;

        public Paging() { }

        public Paging(int page, int pageSize)
        {
            _page = page;
            _pageSize = pageSize;
        }

        public int Page
        {
            get { return Math.Max(0, _page); }
            set { _page = value; }
        }

        public int PageSize
        {
            get { return _pageSize <= 0 ? ApiConstants.MaximumPageSize : _pageSize; }
            set { _pageSize = value; }
        }
    }
}
