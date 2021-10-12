using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;

namespace HanSa.Core.Infrastructure.Utilities
{
    public class JsonHelper
    {
        /// <summary>
        /// 解析JSON数组生成对象实体集合
        /// </summary>
        /// <typeparam name="T">对象类型</typeparam>
        /// <param name="json">json数组字符串(eg.[{"ID":"112","Name":"石子儿"}])</param>
        /// <returns>对象实体集合</returns>
        public static List<T> DeserializeJsonToList<T>(string json) where T : class
        {
            Newtonsoft.Json.JsonSerializer serializer = new Newtonsoft.Json.JsonSerializer();
            StringReader sr = new StringReader(json);
            object o = serializer.Deserialize(new JsonTextReader(sr), typeof(List<T>));
            List<T> list = o as List<T>;
            return list;
        }

        /// <summary>
        /// 对象转换为Json,
        /// </summary>
        /// <param name="en">对象</param>
        /// <returns>Json</returns>
        public static string GetJson(object en)
        {
            try
            {
                string rs = JsonConvert.SerializeObject(en);
                return rs;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
