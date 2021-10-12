using System;
using System.Collections.Generic;
using System.Text;

namespace JC.CoreInterfaces.Tasks
{
    public interface IMessageService
    {
        /// <summary>
        /// 检查回执
        /// </summary>
        /// <param name="msg"></param>
        void SendMessage(string msg);
    }
}
