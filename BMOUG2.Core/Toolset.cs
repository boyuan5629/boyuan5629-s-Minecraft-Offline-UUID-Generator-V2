using System;
using System.Collections.Generic;
using System.Text;

namespace BMOUG2.Core
{
    public static class Toolset
    {
        /// <summary>
        /// 将字符串按空格分割，引号内的内容视为一个整体并移除引号
        /// </summary>
        /// <param name="input">输入的字符串</param>
        /// <returns>分割后的字符串数组</returns>
        public static string[] SplitWithQuotes(this string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Array.Empty<string>();

            List<string> result = new List<string>();
            StringBuilder current = new StringBuilder();
            bool insideQuotes = false;
            char quoteChar = '"';

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                // 处理引号
                if (c == '"' || c == '\'')
                {
                    if (!insideQuotes)
                    {
                        // 进入引号模式
                        insideQuotes = true;
                        quoteChar = c;
                    }
                    else if (c == quoteChar)
                    {
                        // 退出引号模式
                        insideQuotes = false;
                    }
                    continue; // 不添加引号本身
                }

                // 如果在引号内，直接添加字符
                if (insideQuotes)
                {
                    current.Append(c);
                    continue;
                }

                // 不在引号内，处理空格分隔
                if (char.IsWhiteSpace(c))
                {
                    if (current.Length > 0)
                    {
                        result.Add(current.ToString());
                        current.Clear();
                    }
                }
                else
                {
                    current.Append(c);
                }
            }

            // 添加最后一个元素
            if (current.Length > 0)
            {
                result.Add(current.ToString());
            }

            return result.ToArray();
        }

        public static void Pause()
        {
            Console.WriteLine(Language.Get("pause"));
            Console.ReadKey();
        }

        /// <summary>
        /// 获取字符串的实际显示宽度（中文/全角=2，英文/半角=1）
        /// </summary>
        public static int GetDisplayWidth(string str)
        {
            int width = 0;
            foreach (char c in str)
            {
                // 判断是否为全角/宽字符
                if (IsFullWidth(c))
                    width += 2;
                else
                    width += 1;
            }
            return width;
        }

        /// <summary>
        /// 判断字符是否为全角（中文、日文、韩文、全角符号等）
        /// </summary>
        private static bool IsFullWidth(char c)
        {
            // 常用中文范围
            if (c >= 0x4E00 && c <= 0x9FFF) return true;      // 中日韩统一表意文字
            if (c >= 0x3400 && c <= 0x4DBF) return true;      // 扩展A
            if (c >= 0x20000 && c <= 0x2A6DF) return true;    // 扩展B
            if (c >= 0x2A700 && c <= 0x2B73F) return true;    // 扩展C
            if (c >= 0x2B740 && c <= 0x2B81F) return true;    // 扩展D
            if (c >= 0x2B820 && c <= 0x2CEAF) return true;    // 扩展E

            // 全角符号
            if (c >= 0xFF00 && c <= 0xFFEF) return true;      // 全角ASCII
            if (c >= 0x3000 && c <= 0x303F) return true;      // CJK符号和标点
            if (c >= 0x3040 && c <= 0x309F) return true;      // 平假名
            if (c >= 0x30A0 && c <= 0x30FF) return true;      // 片假名
            if (c >= 0xAC00 && c <= 0xD7AF) return true;      // 韩文音节

            // 其他常见宽字符
            if (c == '　') return true;  // 全角空格

            return false;
        }

        /// <summary>
        /// 按显示宽度右补空格
        /// </summary>
        public static string PadRightForDisplay(this string str, int totalWidth)
        {
            int currentWidth = GetDisplayWidth(str);
            int spacesNeeded = totalWidth - currentWidth;
            return str + new string(' ', Math.Max(0, spacesNeeded));
        }

        /// <summary>
        /// 按显示宽度左补空格
        /// </summary>
        public static string PadLeftForDisplay(this string str, int totalWidth)
        {
            int currentWidth = GetDisplayWidth(str);
            int spacesNeeded = totalWidth - currentWidth;
            return new string(' ', Math.Max(0, spacesNeeded)) + str;
        }
    }
}
