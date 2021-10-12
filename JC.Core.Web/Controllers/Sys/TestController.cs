using Microsoft.AspNetCore.Mvc;
using JC.Core.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JC.Core.Web.Controllers.Sys
{
    public class TestController : Controller
    {
        public TestController()
        {

        }

        /// <summary>
        /// 获取随机灵敏
        /// </summary>
        /// <param name="number">个数</param>
        /// <param name="minNum">上限</param>
        /// <param name="maxNum">下限</param>
        /// <returns></returns>
        [IgnoreRightFilter]
        public async Task<IActionResult> GetRandom(int number, int minNum, int maxNum,int seed)
        {
            int j, ii;
            int[] b = new int[number];
            string[] name = new string[number];
            for (ii = 0; ii < number; ii++)
            {
                name[ii] = "张" + (ii+1);
            }

            Random r = new Random();
            if (seed > 0)
            {
                r = new Random(seed);
            }
            List<Stu> stus = new List<Stu>();
            for (j = 0; j < number; j++)
            {
                int i = r.Next(minNum, maxNum + 1);
                int num = 0;
                for (int k = 0; k < j; k++)
                {
                    if (b[k] == i)
                    {
                        num = num + 1;
                    }
                }
                if (num == 0)
                {
                    b[j] = i;

                    Stu stu = new Stu{
                        name=name[j],
                        num=b[j]
                    };
                    stus.Add(stu);
                }
                else
                {
                    j = j - 1;
                }
            }
            IEnumerable<Stu> query = from items in stus orderby items.num ascending select items;
            return Json(new { time = DateTime.Now,value=query }) ;
        }
    }

    /// <summary>
    /// 学生类
    /// </summary>
    public class Stu
    {
        public string name { get; set; }

        public int num { get; set; }
    }
}

    
