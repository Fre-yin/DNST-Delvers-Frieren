namespace FrierenPortrait;

internal static class FrierenGameClock
{
    private const float TicksPerSecond = 60f;
    private static MainFlow flow;

    internal static float Now
    {
        get
        {
            try
            {
                if (flow == null || !flow) flow = UnityEngine.Object.FindObjectOfType<MainFlow>();
                var tick = flow?._campaignData?.TimeData?.Tick ?? 0;
                return tick / TicksPerSecond;
            }
            catch (Exception) { return 0f; }
        }
    }
}
