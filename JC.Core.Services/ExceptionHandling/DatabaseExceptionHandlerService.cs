/*******************************************************************************
* Copyright (C) Jcts.Com
* 
* Author: zj.feng
* Create Date: 2024/12/19
* Description: 数据库异常处理服务实现
* 
* Revision History:
* Date         Author               Description
*
*********************************************************************************/

using JC.Core.Interfaces.ExceptionHandling;
using System;
using System.Text.RegularExpressions;

namespace JC.Core.Services.ExceptionHandling
{
    /// <summary>
    /// 数据库异常处理服务实现
    /// </summary>
    public class DatabaseExceptionHandlerService : IExceptionHandlerService
    {
        /// <summary>
        /// 获取友好的异常信息
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <param name="operationName">操作名称</param>
        /// <returns>友好的异常信息</returns>
        public string GetFriendlyExceptionMessage(Exception ex, string operationName = null)
        {
            if (ex == null)
                return "未知异常";

            // 获取最底层异常
            var innerMostException = GetInnermostException(ex);
            var detailedMessage = GetDetailedExceptionMessage(innerMostException);

            // 如果有操作名称，则包含在消息中
            if (!string.IsNullOrEmpty(operationName))
            {
                return $"{operationName} 失败: {detailedMessage}";
            }

            return detailedMessage;
        }

        /// <summary>
        /// 递归获取最底层异常
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <returns>最底层异常</returns>
        private Exception GetInnermostException(Exception ex)
        {
            while (ex.InnerException != null)
            {
                ex = ex.InnerException;
            }
            return ex;
        }

        /// <summary>
        /// 获取详细的异常信息
        /// </summary>
        /// <param name="ex">异常对象</param>
        /// <returns>详细的异常信息</returns>
        private string GetDetailedExceptionMessage(Exception ex)
        {
            var errorMessage = ex.Message.ToLower();
            var exceptionType = "未知异常";
            string fieldName = null;

            // 匹配字段名
            var match = Regex.Match(ex.Message, @"column ['`]?(\w+)['`]?", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                fieldName = match.Groups[1].Value;
            }

            // 非空字段异常
            if (errorMessage.Contains("cannot be null") || errorMessage.Contains("cannot insert the value null"))
            {
                exceptionType = "字段为空异常";
            }
            // 数据长度异常（SQL Server / MySQL）
            else if (errorMessage.Contains("data too long") ||
                     errorMessage.Contains("value too long") ||
                     errorMessage.Contains("string or binary data would be truncated"))
            {
                exceptionType = "数据长度异常";
            }
            // 外键约束
            else if (errorMessage.Contains("foreign key constraint") ||
                     errorMessage.Contains("cannot add or update"))
            {
                exceptionType = "外键约束异常";
            }
            // 唯一约束
            else if (errorMessage.Contains("duplicate entry") ||
                     errorMessage.Contains("unique constraint"))
            {
                exceptionType = "唯一约束异常";
            }
            // 数据类型异常
            else if (errorMessage.Contains("incorrect") && errorMessage.Contains("value"))
            {
                exceptionType = "数据类型异常";
            }
            // 连接异常
            else if (errorMessage.Contains("connection") || errorMessage.Contains("timeout"))
            {
                exceptionType = "数据库连接异常";
            }
            // 权限异常
            else if (errorMessage.Contains("access denied") || errorMessage.Contains("permission"))
            {
                exceptionType = "数据库权限异常";
            }

            // 构建最终消息
            var friendlyMessage = fieldName != null
                ? $"{fieldName} - {exceptionType}"
                : exceptionType;

            return $"{friendlyMessage} (详细: {ex.Message})";
        }
    }
}
