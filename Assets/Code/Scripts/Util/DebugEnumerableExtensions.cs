using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Util
{
    public static class DebugEnumerableExtensions
    {
        public static string ToDebugString<T>(
            this IEnumerable<T> source,
            string label = null,
            string separator = ", ",
            Func<T, string> formatter = null)
        {
            if (source == null)
            {
                return FormatPrefix(label) + "null";
            }

            var builder = new StringBuilder();
            builder.Append(FormatPrefix(label));
            builder.Append('[');

            int count = 0;
            foreach (T item in source)
            {
                if (count > 0)
                {
                    builder.Append(separator);
                }

                builder.Append(FormatItem(item, formatter));
                count++;
            }

            builder.Append($"] (Count: {count})");
            return builder.ToString();
        }

        public static void DebugLog<T>(
            this IEnumerable<T> source,
            string label = null,
            string separator = ", ",
            Func<T, string> formatter = null,
            UnityEngine.Object context = null)
        {
            Debug.Log(source.ToDebugString(label, separator, formatter), context);
        }

        private static string FormatPrefix(string label)
        {
            return string.IsNullOrEmpty(label) ? string.Empty : $"{label}: ";
        }

        private static string FormatItem<T>(T item, Func<T, string> formatter)
        {
            if (item == null)
            {
                return "null";
            }

            if (item is UnityEngine.Object unityObj && unityObj == null)
            {
                return "null (destroyed)";
            }

            return formatter != null ? formatter(item) : item.ToString();
        }
    }
}