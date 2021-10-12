using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;

namespace JC.Core.Web.Tasks
{
    [Queue("test")]
    public class TestQueue
    {
    }
}
