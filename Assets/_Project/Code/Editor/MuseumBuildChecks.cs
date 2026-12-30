using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Museum.Editor
{
    // Also compiled by PowerShell on GitHub runners without a Unity installation.
    public static class MuseumBuildChecks
    {
        public const string EditorVersion = "6000.6.3f1";

        private static readonly HashSet<string> TextTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".cs", ".ps1", ".sh", ".cmd", ".bat", ".py", ".json", ".asmdef", ".asset",
            ".unity", ".prefab", ".xml", ".yml", ".yaml", ".ini", ".cfg", ".config",
            ".txt", ".env", ".vdf", ".toml", ".properties", ".uss", ".uxml", ".md"
        };

        // Report only the location, never the matched text.
        private static readonly Regex Credential = new Regex(
            @"-----BEGIN (?:[A-Z0-9]+ )*PRIVATE KEY-----|\b(?:gh[pousr]_[A-Za-z0-9]{30,}|github_pat_[A-Za-z0-9_]{40,})\b|" +
            @"\b(?:[A-Z0-9]+_)*(?:api_?key|password|passwd|secret|access_?token|auth_?token|private_?key)\b[""']?\s*[:=]\s*" +
            @"(?![""']?\$)(?:[""'][^""'\r\n]+[""']|[a-z0-9_./+=!-]{8,})",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

        public static void CheckFile(string path)
        {
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Linked project file: " + path);
            var name = Path.GetFileName(path).ToLowerInvariant();
            var extension = Path.GetExtension(name);
            if (name == "config.vdf" || name == ".env" || extension == ".ulf" ||
                extension == ".pfx" || extension == ".p12")
                throw new InvalidDataException("Private configuration file: " + path);

            if (!TextTypes.Contains(extension) && extension != ".pem" && extension != ".key" &&
                !name.StartsWith(".env.", StringComparison.Ordinal))
                return;

            int number = 0;
            foreach (var line in File.ReadLines(path))
            {
                number++;
                if (Credential.IsMatch(line))
                    throw new InvalidDataException($"Possible credential: {path} (line {number})");
            }
        }

        public static void Validate(string root)
        {
            var versionPath = Path.Combine(root, "ProjectSettings", "ProjectVersion.txt");
            using (var file = File.OpenText(versionPath))
            {
                if (file.ReadLine()?.Trim() != "m_EditorVersion: " + EditorVersion)
                    throw new InvalidDataException("Expected Unity " + EditorVersion + " in ProjectVersion.txt");
            }

            foreach (var path in Directory.EnumerateFiles(root))
                CheckFile(path);
            foreach (var folder in new[] { "Assets", "Packages", "ProjectSettings" })
                Scan(Path.Combine(root, folder));
        }

        private static void Scan(string directory)
        {
            if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Linked project directory: " + directory);
            foreach (var file in Directory.EnumerateFiles(directory))
                CheckFile(file);
            foreach (var child in Directory.EnumerateDirectories(directory))
                Scan(child);
        }
    }

#if UNITY_EDITOR
    public sealed class MuseumBuildPreprocessor : UnityEditor.Build.IPreprocessBuildWithReport
    {
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(UnityEditor.Build.Reporting.BuildReport report)
        {
            if (UnityEngine.Application.unityVersion != MuseumBuildChecks.EditorVersion)
                throw new UnityEditor.Build.BuildFailedException("Use Unity " + MuseumBuildChecks.EditorVersion);
            try
            {
                MuseumBuildChecks.Validate(Directory.GetParent(UnityEngine.Application.dataPath).FullName);
            }
            catch (Exception exception)
            {
                throw new UnityEditor.Build.BuildFailedException(exception.Message);
            }
            UnityEngine.Debug.Log("MUSEUM_PREBUILD_OK");
        }
    }
#endif
}
