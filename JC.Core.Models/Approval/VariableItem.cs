using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JC.Core.Models.Approval
{
    public sealed class VariableItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("type")]
        public string? Type { get; set; }

        [JsonPropertyName("value")]
        public object? Value { get; set; }

        [JsonPropertyName("valueUrl")]
        public string? ValueUrl { get; set; }

        [JsonPropertyName("scope")]
        public string? Scope { get; set; }
    }

    public static class VariableExtensions
    {
        public static string? GetString(
            this List<VariableItem>? variables,
            string name)
        {
            if (variables == null || string.IsNullOrWhiteSpace(name))
                return null;

            return variables
                .FirstOrDefault(v => v.Name == name)?
                .Value?
                .ToString();
        }
    }
}
