// SPDX-License-Identifier: BSD-2-Clause


using ClassicUO.Assets;
using ClassicUO.Configuration;
using ClassicUO.Game.UI.Gumps;
using ClassicUO.Utility.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

namespace ClassicUO.Game.Managers
{
    public sealed class SkillsGroup
    {
        private readonly byte[] _list = new byte[60];

        public SkillsGroup()
        {
            for (int i = 0; i < _list.Length; i++)
            {
                _list[i] = 0xFF;
            }
        }

        public SkillsGroup Left { get; set; }
        public SkillsGroup Right { get; set; }
        public int Count;
        public bool IsMaximized;
        public string Name = TazLang.Get("no_name");

        public byte GetSkill(int index)
        {
            if (index < 0 || index >= Count)
            {
                return 0xFF;
            }

            return _list[index];
        }

        public void Add(byte item)
        {
            if (!Contains(item))
            {
                _list[Count++] = item;
            }
        }

        public void Remove(byte item)
        {
            bool removed = false;

            for (int i = 0; i < Count; i++)
            {
                if (_list[i] == item)
                {
                    removed = true;

                    for (; i < Count - 1; i++)
                    {
                        _list[i] = _list[i + 1];
                    }

                    break;
                }
            }

            if (removed)
            {
                Count--;

                if (Count < 0)
                {
                    Count = 0;
                }

                _list[Count] = 0xFF;
            }
        }

        public bool Contains(byte item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (_list[i] == item)
                {
                    return true;
                }
            }

            return false;
        }

        public unsafe void Sort()
        {
            byte* table = stackalloc byte[60];
            int index = 0;

            int count = Client.Game.UO.FileManager.Skills.SkillsCount;

            for (int i = 0; i < count; i++)
            {
                for (int j = 0; j < Count; j++)
                {
                    if (Client.Game.UO.FileManager.Skills.GetSortedIndex(i) == _list[j])
                    {
                        table[index++] = _list[j];

                        break;
                    }
                }
            }

            for (int j = 0; j < Count; j++)
            {
                _list[j] = table[j];
            }
        }

        public void TransferTo(SkillsGroup group)
        {
            for (int i = 0; i < Count; i++)
            {
                group.Add(_list[i]);
            }

            group.Sort();
        }

        public void Save(XmlTextWriter xml)
        {
            xml.WriteStartElement("group");
            xml.WriteAttributeString("name", Name);
            xml.WriteAttributeString("isMaximized", IsMaximized.ToString());
            xml.WriteStartElement("skillids");

            for (int i = 0; i < Count; i++)
            {
                byte idx = GetSkill(i);

                if (idx != 0xFF)
                {
                    xml.WriteStartElement("skill");
                    xml.WriteAttributeString("id", idx.ToString());
                    xml.WriteEndElement();
                }
            }

            xml.WriteEndElement();
            xml.WriteEndElement();
        }
    }

    public sealed class SkillsGroupManager
    {
        /// <summary>
        /// Raised when the default groups change. Groups saved under an older number are replaced with the new defaults.
        /// </summary>
        private const int DEFAULTS_VERSION = 2;

        private bool _isActive;
        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                _isActive = value;
            }
        }

        private readonly World _world;

        public SkillsGroupManager(World world)
        {
            _world = world;
        }

        public readonly List<SkillsGroup> Groups = new List<SkillsGroup>();


        public void Add(SkillsGroup g) => Groups.Add(g);

        /// <summary>Adds a group the player made, above every other.</summary>
        public void AddOnTop(SkillsGroup g) => Groups.Insert(0, g);

        /// <summary>The group that takes a deleted group's skills: the first default one, which can't be deleted.</summary>
        public SkillsGroup Fallback => Groups.Find(g => !IsCustom(g)) ?? Groups[^1];

        private static bool IsCustom(SkillsGroup group) => DefaultSkillGroups.All.All(d => TazLang.Get(d.NameKey) != group.Name);

        public bool Remove(SkillsGroup g)
        {
            SkillsGroup fallback = Fallback;

            if (fallback == g)
            {
                Renderer.Camera camera = Client.Game.Scene.Camera;

                var messageBox = new MessageBoxGump(_world, 200, 125, TazLang.Get("cannot_delete_this_group"), null)
                {
                    X = camera.Bounds.X + camera.Bounds.Width / 2 - 100,
                    Y = camera.Bounds.Y + camera.Bounds.Height / 2 - 62
                };

                UIManager.Add(messageBox);

                return false;
            }

            Groups.Remove(g);
            g.TransferTo(fallback);

            return true;
        }

        public void Load()
        {
            Groups.Clear();

            string path = Path.Combine(SettingsFolders.Account, "skillsgroups.xml");

            if (!File.Exists(path))
            {
                Log.Trace("No skillsgroups.xml file. Creating a default file.");

                MakeDefault();

                return;
            }

            var doc = new XmlDocument();

            try
            {
                doc.Load(path);
            }
            catch (Exception ex)
            {
                MakeDefault();

                Log.Error(ex.ToString());

                return;
            }



            XmlElement root = doc["skillsgroups"];
            if (root != null)
            {
                Boolean.TryParse(root.GetAttribute("isActive"), out _isActive);

                if (!int.TryParse(root.GetAttribute("version"), out int version) || version < DEFAULTS_VERSION)
                {
                    MakeDefault();

                    return;
                }

                foreach (XmlElement xml in root.GetElementsByTagName("group"))
                {
                    var g = new SkillsGroup();
                    g.Name = xml.GetAttribute("name");

                    Boolean.TryParse(xml.GetAttribute("isMaximized"), out g.IsMaximized);

                    XmlElement xmlIdsRoot = xml["skillids"];

                    if (xmlIdsRoot != null)
                    {
                        foreach (XmlElement xmlIds in xmlIdsRoot.GetElementsByTagName("skill"))
                        {
                            g.Add(byte.Parse(xmlIds.GetAttribute("id")));
                        }
                    }

                    g.Sort();
                    Add(g);
                }

                // Groups the player made go on top, even those saved from when they went at the bottom.
                List<SkillsGroup> ordered = Groups.OrderByDescending(IsCustom).ToList();
                Groups.Clear();
                Groups.AddRange(ordered);
            }
        }


        public void Save()
        {
            string path = Path.Combine(SettingsFolders.Account, "skillsgroups.xml");

            using (var xml = new XmlTextWriter(path, Encoding.UTF8)
            {
                Formatting = Formatting.Indented,
                IndentChar = '\t',
                Indentation = 1
            })
            {
                xml.WriteStartDocument(true);
                xml.WriteStartElement("skillsgroups");
                xml.WriteAttributeString("isActive", IsActive.ToString());
                xml.WriteAttributeString("version", DEFAULTS_VERSION.ToString());

                foreach (SkillsGroup k in Groups)
                {
                    k.Save(xml);
                }

                xml.WriteEndElement();
                xml.WriteEndDocument();
            }
        }


        public void MakeDefault()
        {
            Groups.Clear();

            foreach ((string nameKey, SkillEntry.HardCodedName[] skills) in DefaultSkillGroups.All)
            {
                var group = new SkillsGroup { Name = TazLang.Get(nameKey) };

                foreach (SkillEntry.HardCodedName skill in skills)
                {
                    group.Add((byte)skill);
                }

                group.Sort();
                Add(group);
            }

            Save();
        }
    }
}
