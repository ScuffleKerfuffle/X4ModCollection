using System.Text;
using System.Xml.Linq;

namespace X4XMLMaker
{
    internal static class Utils
    {
        private static string steamCommonPath = Environment.GetEnvironmentVariable("SteamCommonPath") ??
                throw new InvalidOperationException("Environment variable 'SteamCommonPath' is not set.");

        private static string x4ModRepoPath = Environment.GetEnvironmentVariable("X4ModRepoPath") ??
            throw new InvalidOperationException("Environment variable 'X4ModRepoPath' is not set.");

        private static readonly string x4Root = Path.Combine(steamCommonPath, "X4 Foundations");

        private static readonly string unpackedRoot = Path.Combine(x4Root, "unpacked");


        #region Properties

        internal static string LibrariesPath => Path.Combine(unpackedRoot, "libraries");
        internal static string RepoPath => x4ModRepoPath;
        internal static string UnpackedPath => unpackedRoot;
        internal static string ExtensionsPath => Path.Combine(x4Root, "extensions");

        #endregion


        internal static void SaveXmlNoBom(string filePath, XElement root)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);
            var doc = new XDocument(new XDeclaration("1.0", "utf-8", null), root);
            using var writer = new StreamWriter(filePath, append: false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            doc.Save(writer);
        }
    }
}
