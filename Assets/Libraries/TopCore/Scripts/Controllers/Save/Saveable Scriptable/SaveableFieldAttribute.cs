using System;

namespace TopCore
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class SaveableFieldAttribute : Attribute
    {
        public string key { get; }

        public SaveableFieldAttribute()
        {
            key = null;
        }

        public SaveableFieldAttribute(string aKey)
        {
            key = aKey;
        }
    }
}