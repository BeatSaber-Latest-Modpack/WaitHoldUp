using SiraUtil.Tools.FPFC;

namespace WaitHoldUp;

// bound in the App container so the static Harmony patch can read SiraUtil's FPFC settings
internal class FpfcState
{
    private static IFPFCSettings? _settings;

    internal static bool Enabled => _settings?.Enabled ?? false;

    public FpfcState(IFPFCSettings settings)
    {
        _settings = settings;
    }
}
