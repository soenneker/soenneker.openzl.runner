using System;
using System.Collections.Generic;
using Soenneker.Utils.PooledStringBuilders;

namespace Soenneker.OpenZl.Runner.Utils;

internal static class ProcessArguments
{
    public static string Join(IEnumerable<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        using var builder = new PooledStringBuilder(stackalloc char[256]);
        foreach (string value in arguments)
        {
            ReadOnlySpan<char> remaining = value.AsSpan(0, value.Length);
            if (builder.Length != 0)
                builder.Append(' ');
            builder.Append('"');

            int index;
            while ((index = remaining.IndexOfAny('"', '\0')) >= 0)
            {
                if (remaining[index] == '\0')
                    throw new ArgumentException("An argument contains a null character.");

                ReadOnlySpan<char> prefix = remaining[..index];
                builder.Append(prefix);
                builder.Append('\\', CountTrailingSlashes(prefix) + 1);
                builder.Append('"');
                remaining = remaining[(index + 1)..];
            }

            builder.Append(remaining);
            int trailing = CountTrailingSlashes(remaining);
            if (trailing != 0)
                builder.Append('\\', trailing);
            builder.Append('"');
        }

        return builder.ToString();
    }

    private static int CountTrailingSlashes(ReadOnlySpan<char> value)
    {
        int end = value.Length;
        while (end > 0 && value[end - 1] == '\\')
            end--;
        return value.Length - end;
    }
}
