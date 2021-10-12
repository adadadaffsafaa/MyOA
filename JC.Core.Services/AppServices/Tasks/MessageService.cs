using JC.CoreInterfaces.Tasks;
using System;
using System.Collections.Generic;
using System.Text;

namespace JC.CoreServices.AppServices.Tasks
{
    public class MessageService: IMessageService
    {
        public void SendMessage(string msg)
        {
            Console.WriteLine($"发送信息{msg}");
        }
    }
}
