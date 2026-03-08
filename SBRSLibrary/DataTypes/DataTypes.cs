using SBRSLibrary.DataTypes;

namespace SBRSLibrary
{
    public struct GameStateSnapshot
    {
        public int frame;
        public byte[] state;
    }

    public struct GameInput
    {
        public byte[] buffer;
    }

    public struct GameInputWithFrame
    {
        public int frame;
        public GameInput input;
    }

    public struct GameCommand
    {
        public byte[] buffer;
    }

    public struct GameMetadata
    {
        public PlayerInputArray[] playerInputs;
    }
}