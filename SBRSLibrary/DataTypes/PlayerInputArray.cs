// https://github.com/BestoGames/BestoNet/blob/main/src/Collections/FrameMetadataArray.cs

namespace SBRSLibrary.DataTypes
{
    public class PlayerInputArray : CircularArray<GameInputWithFrame>
    {
        private int LatestInsertedFrame = -1;
        public PlayerInputArray(int size) : base(size)
        {
        }

        public override void Insert(int frame, GameInputWithFrame value)
        {
            LatestInsertedFrame = frame;
            base.Insert(frame, value);
        }
        public bool ContainsKey(int frame)
        {
            if (Get(frame).frame == frame)
            {
                return true;
            }

            return false;
        }

        public GameInput GetInput(int frame)
        {
            if (ContainsKey(frame))
            {
                GameInputWithFrame data = Get(frame);
                return data.input;
            }
            return default;
        }

        public int GetLatestFrame()
        {
            return LatestInsertedFrame;
        }
    }
}