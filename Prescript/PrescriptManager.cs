using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Input;
namespace Prescript
{
    public class PrescriptManager
    {
        private List<Prescripts> _allPrescripts;
        private List<Prescripts> _recentList;
        private Random rng = new Random();  
        public const int MaxRecent = 5;
        private readonly string _filePath;

        public PrescriptManager(string filePath)
        {
            _filePath = filePath;

            _recentList = new List<Prescripts>();
            _allPrescripts = new List<Prescripts>();

            LoadFromFile();
        }

        private void LoadFromFile()
        {
            _allPrescripts.Clear();

            if (!File.Exists(_filePath))
            {
                return;
            }

            string[] lines = File.ReadAllLines(_filePath);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (line.StartsWith("#"))
                {
                    continue;
                }

                string[] parts = line.Split('|');

                if (parts.Length != 3)
                {
                    continue;
                }

                string message = parts[0].Trim();

                int rarity;
                bool rarityParsed = int.TryParse(parts[1].Trim(), out rarity);

                int minAppear;
                bool minParsed = int.TryParse(parts[2].Trim(), out minAppear);

                if (rarityParsed == false)
                {
                    continue;
                }

                if (minParsed == false)
                {
                    continue;
                }

                Prescripts prescript = new Prescripts(message, rarity, minAppear);

                _allPrescripts.Add(prescript);
            }
        }

        public void Reload()
        {
            LoadFromFile();
        }

        public List<Prescripts> GetAll()
        {
            return _allPrescripts;
        }

        public Prescripts GetNext(int totalPrescriptsSoFar)
        {
            List<Prescripts> eligible = new List<Prescripts>();
            for (int i = 0; i < _allPrescripts.Count; i++)
            {
                Prescripts p = _allPrescripts[i];

                if (totalPrescriptsSoFar >= p.MinAppearAfter && !IsInRecent(p))
                {
                    eligible.Add(p);
                }
            }
            if (eligible.Count == 0)
            {
                for (int i = 0; i < _allPrescripts.Count; i++)
                {
                    Prescripts p = _allPrescripts[i];

                    if (!IsInRecent(p))
                    {
                        eligible.Add(p);
                    }
                }
            }
            int totalWeight = 0;
            for (int i = 0; i < eligible.Count; i++)
            {
                totalWeight += eligible[i].RarityWeight;
            }

            int roll = rng.Next(totalWeight);

            for (int i = 0; i < eligible.Count; i++)
            {
                roll -= eligible[i].RarityWeight;

                if (roll <= 0)
                {
                    RegisterRecent(eligible[i]);
                    return eligible[i];
                }
            }
            if(eligible.Count == 0)
            {
                if (_recentList.Count == 0)
                {
                    return null;
                }

                eligible.AddRange(_recentList);
                _recentList.Clear();
            }   
            Prescripts last = eligible[eligible.Count - 1];
            RegisterRecent(last);
            return last;
        }

        private bool IsInRecent(Prescripts p)
        {
            for (int i = 0; i < _recentList.Count; i++)
            {
                if (_recentList[i] == p)
                    return true;
            }
            return false;
        }

        private void RegisterRecent(Prescripts p)
        {
            _recentList.Add(p);

            if (_recentList.Count > MaxRecent)
            {
                _recentList.RemoveAt(0);
            }
        }
        public int returnTotalNumberList()
        {
            return _allPrescripts.Count;    
        }
    }
}
