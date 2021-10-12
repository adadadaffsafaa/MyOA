using System;
using System.Collections.Generic;
using System.Text;

namespace JC.Core.Models.CBLModel
{
	public class FilterRules
	{
		public string field
		{
			get;
			set;
		}

		public string op
		{
			get;
			set;
		}

		public string value
		{
			get;
			set;
		}

        public DateTime timevalue
        {
            get;
            set;
        }
    }
}
