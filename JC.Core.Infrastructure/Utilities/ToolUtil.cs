using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace JctsSafe.Core.Infrastructure.Utilities
{
    public class ToolUtil
    {
        public static object GetPropertyValue(object obj, string property)
        {
            PropertyInfo propertyInfo = obj.GetType().GetProperty(property);
            return propertyInfo.GetValue(obj, null);
        }
    }
}
