namespace Game.Core
{
    public readonly struct CameraConfiguration
    {
        public CameraConfiguration(float distance, float fieldOfView, float inclination, float horizontalSensitivity, float smoothing, float minimumDistance, float shoulderOffset)
        {
            Distance = distance;
            FieldOfView = fieldOfView;
            Inclination = inclination;
            HorizontalSensitivity = horizontalSensitivity;
            Smoothing = smoothing;
            MinimumDistance = minimumDistance;
            ShoulderOffset = shoulderOffset;
        }

        public float Distance { get; }
        public float FieldOfView { get; }
        public float Inclination { get; }
        public float HorizontalSensitivity { get; }
        public float Smoothing { get; }
        public float MinimumDistance { get; }
        public float ShoulderOffset { get; }

        public static CameraConfiguration Validate(CameraConfiguration value)
        {
            return new CameraConfiguration(
                Clamp(value.Distance, 3f, 30f),
                Clamp(value.FieldOfView, 20f, 90f),
                Clamp(value.Inclination, 20f, 80f),
                Clamp(value.HorizontalSensitivity, 0.01f, 20f),
                Clamp(value.Smoothing, 0f, 1f),
                Clamp(value.MinimumDistance, 0.5f, 5f),
                Clamp(value.ShoulderOffset, 0f, 2f));
        }

        private static float Clamp(float value, float minimum, float maximum)
        {
            if (value < minimum)
                return minimum;
            if (value > maximum)
                return maximum;
            return value;
        }
    }
}
