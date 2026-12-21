using System;
using System.Collections.Generic;
using System.Text;

namespace Soenneker.OpenZl.Runner.Utils;

internal static class ProcessArguments
{
    public static string Join(IEnumerable<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        var builder = new StringBuilder(128);
        foreach (string value in arguments)
        {
            if (value.Contains('\0')) throw new ArgumentException("An argument contains a null character.");
            if (builder.Length != 0) builder.Append(' ');
            builder.Append('"');

            int start = 0;
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] != '"') continue;
                int slashes = 0;
                while (i > start + slashes && value[i - slashes - 1] == '\\') slashes++;
                builder.Append(value, start, i - start).Append('\\', slashes + 1).Append('"');
                start = i + 1;
            }

            int trailing = 0;
            while (value.Length > start + trailing && value[value.Length - trailing - 1] == '\\') trailing++;
            builder.Append(value, start, value.Length - start).Append('\\', trailing).Append('"');
        }
        return builder.ToString();
    }
}
