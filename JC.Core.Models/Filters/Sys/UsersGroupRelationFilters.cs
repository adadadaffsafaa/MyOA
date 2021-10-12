using System;

namespace JC.Core.Models.Filters
{
    public class UsersGroupRelationFilters :BaseFilter
    {
        public String UsersId { get; set; }

        public String GroupId { get; set; }
    }
}
