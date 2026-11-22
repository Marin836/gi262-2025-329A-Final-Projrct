using UnityEngine;

namespace Solution
{
    public class KeyItem : Identity
    {
        public string ItemType = "Key";

        public override void SetUP()
        {
            base.SetUP();
            Name = "Key";
        }

        public override bool Hit()
        {
            if (mapGenerator == null) return false;

            return mapGenerator.CollectQuestItem(true, this);
        }
    }
}