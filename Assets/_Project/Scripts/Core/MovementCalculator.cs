namespace Game.Core
{
    public static class MovementCalculator
    {
        public static float MoveTowards(float current, float target, float acceleration, float deltaTime)
        {
            if (deltaTime <= 0f)
                return current;
            if (target == 0f)
                return MoveTowardsZero(current, acceleration, deltaTime);

            float difference = target - current;
            float step = acceleration * deltaTime;
            if (difference > 0f)
                return current + StepMagnitude(difference, step);
            if (difference < 0f)
                return current - StepMagnitude(-difference, step);
            return current;
        }

        public static float CalculateAgentSpeed(float baseSpeed, float speedPercent)
        {
            float clampedPercent = System.Math.Max(0f, speedPercent);
            return baseSpeed * clampedPercent / 100f;
        }

        private static float MoveTowardsZero(float current, float braking, float deltaTime)
        {
            float step = braking * deltaTime;
            if (current > 0f)
                return current - StepMagnitude(current, step);
            if (current < 0f)
                return current + StepMagnitude(-current, step);
            return 0f;
        }

        private static float StepMagnitude(float difference, float step)
        {
            return difference < step ? difference : step;
        }
    }
}
