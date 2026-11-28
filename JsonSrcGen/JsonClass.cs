using System.Collections.Generic;

namespace JsonSrcGen
{
    public class JsonClass
    {
        public JsonClass(string name, string classNamespace, List<JsonProperty> properties, bool ignoreNull, bool structRef = false, bool readOnly = false)
        {
            Name = name;
            Namespace = classNamespace;
            Properties = properties;
            IgnoreNull = ignoreNull;
            StructRef = structRef;
            ReadOnly = readOnly;
        }

        public IReadOnlyCollection<JsonProperty> Properties
        {
            get;
        }

        public string Name 
        {
            get;
        }

        public string Namespace
        {
            get;
        }

        public bool IgnoreNull
        {
            get;
        }

        public bool StructRef
        {
            get;
        }

        internal bool CanFormatMvcRoot { get; set; }
        internal bool CanReadMvcRoot { get; set; }

        public bool ReadOnly
        {
            get;
        }

        public string FullName => string.IsNullOrEmpty(Namespace) ? Name : $"{Namespace}.{Name}";
    }
}