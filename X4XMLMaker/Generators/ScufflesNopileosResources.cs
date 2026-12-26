using System.Xml;
using System.Xml.Linq;
using X4XMLMaker.Interfaces;
using static X4XMLMaker.Utils;

namespace X4XMLMaker.Generators
{
    internal class ScufflesNopileosResources : IModGenerator
    {
        #region Fields

        const string gasResources = "methane helium hydrogen";

        static readonly string baseRegionsPath = Path.Combine(LibrariesPath, "region_definitions.xml");
        static readonly XDocument regionsDoc = XDocument.Load(baseRegionsPath);
        static readonly XElement regionsDiffRoot = new("diff");

        #endregion

        #region Private Methods

        /// <summary>
        /// the first region is all about the gas clouds, so we can just replace the <resources> attribute on the <nebula> node.
        /// </summary>
        private static void AddRegion1ReplaceElement()
        {
            var region1Name = "region_cluster_04_sector_001";
            var resourcesNode = new XAttribute("sel", $"/regions/region[@name='{region1Name}']/fields/nebula/@resources");

            regionsDiffRoot.Add(new XElement("replace", resourcesNode, gasResources));
        }

        /// <summary>
        /// This does the heavy lifting of adding the "replace" node to the <diff> node.
        /// </summary>
        /// <param name="regionsDoc"></param>
        /// <param name="regionName"></param>
        private static void AddRegion2Or3ReplaceElement(string regionName)
        {
            XElement regionOriginalFields = regionsDoc.Descendants("region")
                                                      .First(element => (string?)element.Attribute("name") == regionName)
                                                      .Element("fields")!;
            // Clone the nebula node and update its resources attribute
            var regionNebulaNode = new XElement(regionOriginalFields.Element("nebula")!);
            regionNebulaNode.SetAttributeValue("resources", gasResources);

            // Assemble the new <fields> block
            var asteroidNodes = new XElement[]{
                                                CreateAsteroid("asteroid_highyield_v1",     "asteroidxl", "0.06", "4", "18000", "0.55", "1"),
                                                CreateAsteroid("asteroid_highyield_sil_v1", "asteroidxl", "0.06", "4", "18000", "0.55", "1"),
                                                CreateAsteroid("asteroid_ice_l",            null,         "0.35", "4", "35000", "0.05", "0.325"),
                                                CreateAsteroid("asteroid_nividium_l",       null,         "0.1",  "4", "12000", "0.8",  "1")
                                              };

            var regionNewFields = new XElement("fields", regionNebulaNode, asteroidNodes);
            var regionFieldsSelector = new XAttribute("sel", $"/regions/region[@name='{regionName}']/fields");

            //Finally, add the <replace> rule to the diff document
            regionsDiffRoot.Add(new XElement("replace", regionFieldsSelector, regionNewFields));
        }

        /// <summary>
        /// Creates an asteroid XML element with its resource group and generation settings.
        /// </summary>
        /// <param name="groupRef">The resource group reference for the asteroid.</param>
        /// <param name="asteroidSize">The level-of-detail rule, or null or empty to omit it.</param>
        /// <param name="densityFactor">The asteroid density factor.</param>
        /// <param name="rotVar">The asteroid rotation variation.</param>
        /// <param name="noiseScale">The scale used for noise generation.</param>
        /// <param name="minNoise">The minimum noise value.</param>
        /// <param name="maxNoise">The maximum noise value.</param>
        /// <returns>An XElement representing the configured asteroid.</returns>
        private static XElement CreateAsteroid(string groupRef, string? asteroidSize, string densityFactor, string rotVar, string noiseScale, string minNoise, string maxNoise)
        {
            var asteroidElement = new XElement("asteroid", new XAttribute("groupref", groupRef));

            if (!string.IsNullOrEmpty(asteroidSize))
                asteroidElement.Add(new XAttribute("lodrule", asteroidSize));

            asteroidElement.Add(new XAttribute("densityfactor", densityFactor),
                                new XAttribute("rotation", "360"),
                                new XAttribute("rotationvariation", rotVar),
                                new XAttribute("noisescale", noiseScale),
                                new XAttribute("seed", "26041984"),
                                new XAttribute("minnoisevalue", minNoise),
                                new XAttribute("maxnoisevalue", maxNoise));
            return asteroidElement;
        }

        #endregion

        #region Interface Implementation

        public void GenerateXML()
        {
            //Region 1 is unique because it has only gas in it.
            AddRegion1ReplaceElement();

            //Region 2 and 3 are identical except for their name, so we can use the same method for both.
            //Note that this means I intentionally dumped the extra volumetric fog from region 2. Adding it back will be a chore.
            AddRegion2Or3ReplaceElement("region2_cluster_04_sector_001");
            AddRegion2Or3ReplaceElement("region3_cluster_04_sector_001");

            SaveXmlNoBom(Path.Combine(RepoPath, GetType().Name, "libraries", "region_definitions.xml"), regionsDiffRoot);
        }

        #endregion
    }
}
