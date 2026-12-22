using System;
using System.Collections.Generic;
using Verse;

namespace DD
{
    public class HediffCompProperties_ModifyAge : HediffCompProperties
    {
        public AgeUtils.AgeUpdateMethod updateMethod;

        public GameTime ageAdjustment, duration;

        //Only used by MultAge. 1 = normal aging, 2 = twice as fast, 0.5 = half speed, 0 = no aging.
        public float ageRate = 1f;

        public HediffCompProperties_ModifyAge()
        {
            compClass = typeof(HediffComp_ModifyAge);
        }

        public AgeUtils.AgeUpdateMethod Method => updateMethod;

        public int AgeChangeAmount => ageAdjustment.TickRange.RandomInRange;
        public int DurationAmount => duration.TickRange.RandomInRange;

        //MultAge without a duration lasts for as long as the hediff does.
        public bool Permanent => updateMethod == AgeUtils.AgeUpdateMethod.MultAge && duration == null;

        public override IEnumerable<string> ConfigErrors(HediffDef parentDef)
        {
            foreach (string error in base.ConfigErrors(parentDef))
            {
                yield return error;
            }

            if (updateMethod == AgeUtils.AgeUpdateMethod.MultAge)
            {
                if (ageRate < 0f)
                {
                    yield return "HediffCompProperties_ModifyAge: ageRate can't be negative. Use AddAge with a negative ageAdjustment to make a pawn younger.";
                }
            }
            else if (ageAdjustment == null || duration == null)
            {
                yield return "HediffCompProperties_ModifyAge: " + updateMethod + " needs both ageAdjustment and duration.";
            }
        }
    }
}