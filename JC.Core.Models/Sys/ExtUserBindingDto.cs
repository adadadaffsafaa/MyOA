using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Models.Sys
{
    public class ExtUserBindingDto
    {
        public string Id { get; set; }
        public string Provider { get; set; } = "keycloak"; // 固定'keycloak'
        public string Subject { get; set; }                // Keycloak 的 sub
        public string Username { get; set; }               // preferred_username（可空）
        public string Email { get; set; }                  // 邮箱（可空）
        public string LocalUserId { get; set; }              // 你 OA 用户表主键
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
    }
}
