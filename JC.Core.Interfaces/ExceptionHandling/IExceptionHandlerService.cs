/*******************************************************************************
* Copyright (C) Jcts.Com
* 
* Author: zj.feng
* Create Date: 2024/12/19
* Description: 异常处理服务接口
* 
* Revision History:
* Date         Author               Description
*
*********************************************************************************/

using System;

namespace JC.Core.Interfaces.ExceptionHandling
{
    /// <summary>
    /// 异常处理服务接口
    /// </summary>
    public interface IExceptionHandlerService
    {
        /// <summary>
        /// 获取友好的异常信息
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="operationName">操作名称</param>
        /// <returns>友好的异常信息</returns>
        string GetFriendlyExceptionMessage(Exception ex, string operationName = null);
    }
}
