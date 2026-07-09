namespace Ericsson.Core.Models
{
    /// <summary>
    /// Main model for embeddable application manifest
    /// This model contains all information from manifest.json
    /// </summary>
    public class EmbeddableApplicationManifest
    {
        /// <summary>
        /// Name of application
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// Description about application
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// The current version
        /// </summary>
        public string CurrentVersion { get; set; }
        
        /// <summary>
        /// The created person
        /// </summary>
        public string CreatedBy { get; set; }
        
        /// <summary>
        /// The created date
        /// </summary>
        public string CreatedDate { get; set; }
        
        /// <summary>
        /// The updated person
        /// </summary>
        public string UpdatedBy { get; set; }
        
        /// <summary>
        /// The updated date
        /// </summary>
        public string UpdatedDate { get; set; }
        
        /// <summary>
        /// The release note for this version
        /// </summary>
        public string UpdatedInformation { get; set; }
        
        /// <summary>
        /// The main language of this application
        /// </summary>
        public string PackageLanguage { get; set; }
        
        /// <summary>
        /// All dependencies of this application, could be js/css
        /// </summary>
        public EmbeddableApplicationManifestDependency Dependencies { get; set; }
    }

    /// <summary>
    /// The dependency object
    /// </summary>
    public class EmbeddableApplicationManifestDependency
    {
        /// <summary>
        /// Path to main html file
        /// </summary>
        public string MainHtml { get; set; }
        
        /// <summary>
        /// All other resources (js/css)
        /// </summary>
        public EmbeddableApplicationManifestDependencyResource[] Resources { get; set; }
    }

    /// <summary>
    /// The resource object
    /// </summary>
    public class EmbeddableApplicationManifestDependencyResource
    {
        /// <summary>
        /// Type of resource
        /// </summary>
        public EmbeddableApplicationManifestDependencyResourceType Type { get; set; }
        
        /// <summary>
        /// Path to resource, can be relative path to local file or absolute path to external resource
        /// </summary>
        public string Path { get; set; }
        
        /// <summary>
        /// Flag to know if this resource is local or external
        /// </summary>
        public bool IsLocal { get; set; }
        
        /// <summary>
        /// ContentId of resource after publish to EPiServer
        /// </summary>
        public int ContentId { get; set; }
    }

    /// <summary>
    /// Enum of resource type
    /// </summary>
    public enum EmbeddableApplicationManifestDependencyResourceType
    {
        Css,
        Js
    }
}