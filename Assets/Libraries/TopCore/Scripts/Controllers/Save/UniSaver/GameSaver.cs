namespace TopCore
{
    public class GameSaver
    {
        private readonly ISaver _saver;

        public GameSaver(ISaver saver)
        {
            _saver = saver;
        }

        public void Save(object obj, string keyPrefix)
        {
            _saver.Save(obj, keyPrefix);
        }

        public void Load(object obj, string keyPrefix)
        {
            _saver.Load(obj, keyPrefix);
        }
    }
}