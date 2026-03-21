namespace SBRSLibrary.Core
{
    public interface ISessionCallbacks
    {
        // Called when the session starts, after all initilization is finished.
        void OnSessionStart();
        // Called when the session ends.
        void OnSessionEnd();
        void SaveState(Frame frame);
        void LoadState(Frame frame);
        void AdvanceFrame();
    }
}