using System.Xml.Linq;
using X4XMLMaker.Interfaces;
using static X4XMLMaker.Utils;

namespace X4XMLMaker.Generators
{
    internal class ScufflesSpeedBuilding : IModGenerator
    {
        public void GenerateXML()
        {   
            var wareFiles = GetAllWaresFiles();

            // Now we have a list of all the wares.xml files we want to process. Let's get started.
            var waresDiffRoot = new XElement("diff");


            foreach (var file in wareFiles)
            {
                ProcessFile(file, waresDiffRoot);
            }

            string modName = GetType().Name;
            string waresOutputPath = Path.Combine(RepoPath, modName, "libraries", "wares.xml");
            SaveXmlNoBom(waresOutputPath, waresDiffRoot);
        }

        private static List<string> GetAllWaresFiles()
        {

            // We are trying to find -every- module in the game, including the DLCs.
            // We create an empty list first.
            var wareFiles = new List<string>();

            // We add the base game wares.xml file first, if it exists.
            string baseWares = Path.Combine(LibrariesPath, "wares.xml");
            if (File.Exists(baseWares))
                wareFiles.Add(baseWares);

            // Then we look for DLCs and add their wares.xml files, if they exist.
            // Luckily for us, Egosoft names all of their DLC folders with the prefix "ego_dlc_", so we can use that to find them.
            foreach (string dlcDir in Directory.GetDirectories(UnpackedPath, "ego_dlc_*").OrderBy(d => d))
            {
                string dlcWares = Path.Combine(dlcDir, "libraries", "wares.xml");
                if (File.Exists(dlcWares))
                    wareFiles.Add(dlcWares);
            }

            return wareFiles;
        }

        private static void ProcessFile(string foundWaresFileName, XElement waresDiffRoot)
        {
            var targetBuildTime = "0.1";
            var seenSelectors = new HashSet<string>(StringComparer.Ordinal);
            int addedFromThisFile = 0;
            
            var wareFilePath = Path.GetDirectoryName(foundWaresFileName);
            var dlcName = wareFilePath?.Replace(@"\libraries", string.Empty).Replace(UnpackedPath, string.Empty).Replace(@"\", string.Empty);
            var dlcPath = Path.Combine(ExtensionsPath, dlcName!);
            var contentFilePath = Path.Combine(dlcPath, "content.xml");
            var exists = File.Exists(contentFilePath);

            string sourceLabel = "Main Game";

            if (exists)
            {
                var contentDoc = XDocument.Load(contentFilePath);
                sourceLabel = (string)contentDoc.Root!.Attribute("name")!;                                 
            }

            waresDiffRoot.Add(new XText("\n\n "),
                                  new XComment($" ====== {sourceLabel} ====="),
                                  new XText("\n\n "));

            XDocument doc = XDocument.Load(foundWaresFileName);
            var moduleWares = doc.Descendants("ware")
                .Where(w =>
                {
                    string? tags = (string?)w.Attribute("tags");
                    if (string.IsNullOrWhiteSpace(tags)) return false;
                    return tags.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                               .Contains("module", StringComparer.Ordinal);
                });

            foreach (XElement ware in moduleWares)
            {
                string? wareId = (string?)ware.Attribute("id");
                if (string.IsNullOrWhiteSpace(wareId)) continue;

                foreach (XElement prod in ware.Elements("production"))
                {
                    if (prod.Attribute("time") is null) continue;

                    string? method = (string?)prod.Attribute("method");
                    string sel = string.IsNullOrWhiteSpace(method)
                        ? $"/wares/ware[@id='{wareId}']/production/@time"
                        : $"/wares/ware[@id='{wareId}']/production[@method='{method}']/@time";

                    if (seenSelectors.Add(sel))
                    {
                        waresDiffRoot.Add(new XElement("replace",
                            new XAttribute("sel", sel),
                            targetBuildTime));
                        addedFromThisFile++;
                        waresDiffRoot.Add(new XText("\n"));
                    }
                }
            }

            if(addedFromThisFile == 0)
            {
                waresDiffRoot.Add(new XComment($" No module production nodes found in {sourceLabel}."));
            }

            Console.WriteLine($"[Wares] {sourceLabel}: {addedFromThisFile} module production nodes added.");
        }
    }
}
