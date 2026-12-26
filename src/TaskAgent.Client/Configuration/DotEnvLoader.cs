namespace TaskAgent.Client.Configuration;

public static class DotEnvLoader
{
    public static void Load(string path)
    {
        if (!File.Exists(path))
        {
            return;
        }

        var lineNumber = 0;
        foreach (var line in File.ReadLines(path))
        {
            lineNumber++;
            var entry = line.Trim();
            if (entry.Length == 0 || entry.StartsWith('#'))
            {
                continue;
            }

            var separator = entry.IndexOf('=');
            if (separator <= 0)
            {
                throw new FormatException($"Invalid .env entry at {path}:{lineNumber}.");
            }

            var key = entry[..separator].Trim();
            var value = entry[(separator + 1)..].Trim();
            if (key.Length == 0)
            {
                throw new FormatException($"Invalid .env entry at {path}:{lineNumber}.");
            }

            if (value.Length >= 2
                && ((value[0] == '"' && value[^1] == '"')
                    || (value[0] == '\'' && value[^1] == '\'')))
            {
                value = value[1..^1];
            }
            else if (value.StartsWith('"') || value.StartsWith('\''))
            {
                throw new FormatException($"Invalid .env value at {path}:{lineNumber}.");
            }

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
