using UnityEngine;

namespace Solution
{
    public class OOPFireStormItem : Identity
    {
        public override bool Hit()
        {
            if (mapGenerator == null) return false;

            return mapGenerator.CollectQuestItem(false, this);
        }
    }
}