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
            get
            {
                return _page;
            }

            set => Math.Max(0, _page);
        }

        public int PageSize
        {
            get
            {
                return _pageSize;
            }

            set => _pageSize = value <= 0 ? ApiConstants.MaximumPageSize : value;
        }
    }
}
