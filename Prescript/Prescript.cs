using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prescript
{
    public class Prescripts
    {
        public string Message { get; }
        public int RarityWeight { get; }
        public int MinAppearAfter { get; }

        public Prescripts(string message, int rarityWeight, int minAppearAfter)
        {
            Message = message;
            RarityWeight = rarityWeight;
            MinAppearAfter = minAppearAfter;
        }
    }
}
