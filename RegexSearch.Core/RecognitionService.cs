using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace RegexSearch.Core
{
    public sealed class MatchResult
    {
        public int Number { get; set; }
        public string Value { get; set; } = "";
        public int Position { get; set; }
        public int Length { get; set; }
    }

    public static class RecognitionService
    {
        // Запрещаем совпадение внутри более длинного буквенно-цифрового идентификатора.
        private const string Pattern =
            @"(?<![A-Za-zА-Яа-яЁё0-9_])ДОГ-[0-9]{4}-[0-9]{3}(?![A-Za-zА-Яа-яЁё0-9_])";

        public static List<MatchResult> FindByRegex(string text)
        {
            var result = new List<MatchResult>();
            if (string.IsNullOrEmpty(text)) return result;

            int number = 1;
            foreach (Match m in Regex.Matches(text, Pattern))
            {
                result.Add(new MatchResult {
                    Number = number++, Value = m.Value,
                    Position = m.Index, Length = m.Length
                });
            }
            return result;
        }

        // Независимый автоматный поиск: проверяет каждый возможный старт.
        public static List<MatchResult> FindByAutomaton(string text)
        {
            var result = new List<MatchResult>();
            if (string.IsNullOrEmpty(text)) return result;

            int number = 1;
            for (int start = 0; start < text.Length; start++)
            {
                if (!IsLeftBoundary(text, start)) continue;
                int p = start;
                if (!ReadLiteral(text, ref p, "ДОГ-")) continue;

                bool ok = true;
                for (int i = 0; i < 4; i++)
                    if (p >= text.Length || !IsDigit(text[p++])) { ok = false; break; }
                if (!ok || p >= text.Length || text[p++] != '-') continue;

                for (int i = 0; i < 3; i++)
                    if (p >= text.Length || !IsDigit(text[p++])) { ok = false; break; }
                if (!ok || !IsRightBoundary(text, p)) continue;

                result.Add(new MatchResult {
                    Number = number++, Value = text.Substring(start, p - start),
                    Position = start, Length = p - start
                });
            }
            return result;
        }

        private static bool ReadLiteral(string text, ref int p, string value)
        {
            foreach (char expected in value)
            {
                if (p >= text.Length || text[p] != expected) return false;
                p++;
            }
            return true;
        }

        private static bool IsDigit(char c) => c >= '0' && c <= '9';

        private static bool IsWord(char c) =>
            c == '_' || (c >= '0' && c <= '9') ||
            (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
            (c >= 'А' && c <= 'Я') || (c >= 'а' && c <= 'я') ||
            c == 'Ё' || c == 'ё';

        private static bool IsLeftBoundary(string text, int p) =>
            p == 0 || !IsWord(text[p - 1]);

        private static bool IsRightBoundary(string text, int p) =>
            p == text.Length || !IsWord(text[p]);
    }
}