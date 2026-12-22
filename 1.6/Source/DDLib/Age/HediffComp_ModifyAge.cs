using UnityEngine;
using Verse;
using RimWorld;

namespace DD
{
    public class HediffComp_ModifyAge : HediffComp
    {
        //MultAge applies its change in batches instead of every tick, to keep it cheap.
        private const int RateInterval = 250;

        private long amount;
        private float pendingTicks; //MultAge only. Aging owed to (or by) the pawn that hasn't been applied yet.
        private TimeKeeper timer = new TimeKeeper();

        private HediffCompProperties_ModifyAge valProps => (HediffCompProperties_ModifyAge)props;

        private bool IsRate => valProps.Method == AgeUtils.AgeUpdateMethod.MultAge;

        private string RateLabel => "Aging rate: x" + valProps.ageRate.ToString("0.##");

        public override string CompLabelInBracketsExtra => valProps.Permanent ? base.CompLabelInBracketsExtra : timer.Remaining.ToStringTicksToPeriodVague();

        public override string CompTipStringExtra => IsRate ? RateLabel : "Remaining:\n-Age Adjustment: " + ((int)(amount * timer.Remaining)).ToStringTicksToPeriodVague(true) + "\n-Duration: " + timer.Remaining.ToStringTicksToPeriodVague(false, false);

        public override string CompDebugString() => valProps.Permanent ? RateLabel : "Duration: " + timer.Remaining.ToStringSecondsFromTicks();

        public override bool CompShouldRemove => base.CompShouldRemove || (!IsRate && amount == 0) || (!valProps.Permanent && timer.Expired);

        public override void CompPostMake()
        {
            if (valProps.Permanent)
            {
                return;
            }

            int hediffDuration = valProps.DurationAmount;

            if (!IsRate)
            {
                amount = valProps.AgeChangeAmount / hediffDuration;
            }

            timer.Update(hediffDuration);
        }

        public override void CompExposeData()
        {
            Scribe_Deep.Look(ref timer, "timer", 0);
            Scribe_Values.Look(ref amount, "amount", 0);
            Scribe_Values.Look(ref pendingTicks, "pendingTicks", 0f);
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            switch (valProps.Method)
            {
                case AgeUtils.AgeUpdateMethod.AddAge:
                    AgeUtils.AddPawnAge(Pawn, amount);
                    break;
                case AgeUtils.AgeUpdateMethod.SetAge:
                    AgeUtils.SetPawnAge(Pawn, amount);
                    break;
                case AgeUtils.AgeUpdateMethod.MultAge:
                    if (Pawn.IsHashIntervalTick(RateInterval))
                    {
                        ApplyAgeRate();
                    }
                    break;
            }
        }

        private void ApplyAgeRate()
        {
            //The game already ages the pawn at x1, so only the difference is applied here.
            pendingTicks += (valProps.ageRate - 1f) * RateInterval;

            long wholeTicks = (long)pendingTicks;

            if (wholeTicks > 0)
            {
                AgeUtils.AddPawnAge(Pawn, wholeTicks);
                pendingTicks -= wholeTicks;
            }
            else if (wholeTicks < 0)
            {
                pendingTicks += AgeUtils.RewindWithinCurrentYear(Pawn, -wholeTicks);
            }
        }
    }
}