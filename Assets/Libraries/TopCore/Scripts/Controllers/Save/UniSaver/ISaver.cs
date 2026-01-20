namespace TopCore
{
    public interface ISaver
    {
        public void Load(object obj, string keyPrefix);

        public void Save(object obj, string keyPrefix);

        public bool Contains(object obj, string keyPrefix);

    }
}