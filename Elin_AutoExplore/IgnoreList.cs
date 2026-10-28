using BepInEx.Configuration;
using System.Collections.Generic;

namespace Elin_AutoExplore
{
    public class IgnoreList
    {
        public IgnoreList(ConfigEntry<string> gathering, ConfigEntry<string> mining, ConfigEntry<string> pickup)
        {
            this.Gathering = new NameList(gathering);
            this.Mining = new NameList(mining);
            this.Pickup = new NameList(pickup);
        }

        public NameList Gathering { get; }
        public NameList Mining { get; }
        public NameList Pickup { get; }

        public class NameList
        {
            private readonly ConfigEntry<string> config;
            private readonly Dictionary<string, string> names;

            public NameList(ConfigEntry<string> config)
            {
                this.config = config;
                this.names = IgnoreNames.Parse(config.Value);
            }

            public bool Contains(string name) => this.names.ContainsKey(IgnoreNames.Key(name));

            public void Add(string name)
            {
                this.names[IgnoreNames.Key(name)] = name.Trim();
                this.config.Value = string.Join(",", this.names.Values);
            }

            public void Remove(string name)
            {
                this.names.Remove(IgnoreNames.Key(name));
                this.config.Value = string.Join(",", this.names.Values);
            }
        }
    }
}
