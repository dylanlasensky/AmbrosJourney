// Keep the old compass test available to existing tools
#if UNITY_EDITOR
// Winter now keeps the arrow on instead of showing the old popup
// The Winter checks cover that change and how older progress is handled
public static class CompassNoticeChecks
{
    public static void Run()=>WinterRefinementChecks.Run();
}
#endif
