using Boyuan5629_codebase.Base;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Linq;

namespace BMOUG2.Core
{
    public class Write_to_whitelist
    {
        private class WhitelistEntry
        {
            [JsonPropertyName("uuid")]
            public required string Uuid { get; set; }

            [JsonPropertyName("name")]
            public required string Name { get; set; }
        }

        public static bool AddToWhitelist(string whitelistPath, string playerName, string playerUuid)
        {
            // 验证参数
            if (string.IsNullOrWhiteSpace(whitelistPath))
                throw new ArgumentException("Whitelist path cannot be null or empty.", nameof(whitelistPath));
            if (string.IsNullOrWhiteSpace(playerName))
                throw new ArgumentException("Player name cannot be null or empty.", nameof(playerName));
            if (string.IsNullOrWhiteSpace(playerUuid))
                throw new ArgumentException("Player UUID cannot be null or empty.", nameof(playerUuid));

            // 检查白名单文件是否存在
            if (!File.Exists(whitelistPath))
                throw new FileNotFoundException($"Whitelist file not found at path: {whitelistPath}");
            try
            {
                List<WhitelistEntry> whitelist = [];
                string OriginalContent = File.ReadAllText(whitelistPath);
                whitelist = JsonSerializer.Deserialize<List<WhitelistEntry>>(OriginalContent) ?? [];

                // 检查玩家是否已经在白名单中
                // 精确检查
                bool exists = whitelist.Any(e =>
                    e.Uuid.Equals(playerUuid, StringComparison.OrdinalIgnoreCase) ||
                    e.Name.Equals(playerName, StringComparison.OrdinalIgnoreCase)
                );

                if (exists)
                {
                    Variable.Log.Add($"Player {playerName} or UUID {playerUuid} is already in the whitelist.", Log_Builder.Level.Info);
                    return false;
                }

                // 创建新的白名单条目
                whitelist.Add(new WhitelistEntry()
                {
                    Uuid = playerUuid,
                    Name = playerName
                });

                var options = new JsonSerializerOptions()
                {
                    WriteIndented = true,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                };

                // 将更新后的白名单内容写回文件
                string updatedContent = JsonSerializer.Serialize(whitelist, options);
                File.WriteAllText(whitelistPath, updatedContent);
            }
            catch (Exception ex)
            {
                Variable.Log.Add($"File operation failed on {whitelistPath}: {ex.Message}", Log_Builder.Level.Error);
                throw;
            }

            return true;
        }
    }
}
