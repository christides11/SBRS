using SBRSLibrary.Messages;
using SBRSLibrary.Transports;

namespace SBRSLibrary.DataTypes
{
    public struct SessionConfiguration : INetworkMessage
    {
        // Simulation
        public int tickRate;
        public int rollbackWindow;
        public int checksumInterval;
        public bool crossplatformChecksum;

        // Input
        public bool deltaCompressInputs;
        public ClientInputDelayType inputDelayType;
        public int fixedInputDelay;
        public int variableInputDelayMin;
        public int variableInputDelayMax;
        public int variableInputDelayScalingStart;
        /// <summary>
        /// How many frames the local player input delay must differ from the requested server delay before it gets changed.
        /// </summary>
        public int variableInputDelayCorrectionLimit;
        /// <summary>
        /// How many frames the server will wait for a verified input from a player before forcing them to repeat their
        /// last verified input.
        /// </summary>
        public int forceInputReplacementAfter;
        
        // Time
        /// <summary>
        /// How often the server sends time correction messages per second.
        /// </summary>
        public int timePackageSendRate;
        /// <summary>
        /// How much the local client time must differ from the server's before it tries to correct. Defined in frames.
        /// </summary>
        public int correctionFrameLimit;
        /// <summary>
        /// How long the server waits to start the simulation after the first client request it. Gives other clients time to be ready.
        /// </summary>
        public int sessionStartWaitTime;
        /// <summary>
        /// The minimum timescale of the server based on the average ping of the room. Defined as a percentage.
        /// </summary>
        public int timescaleMinimum;
        /// <summary>
        /// The average ping where scaling towards timescale minimum starts.
        /// </summary>
        public int timescalePingStart;
        /// <summary>
        /// The average ping where scaling towards timescale minimum ends.
        /// </summary>
        public int timescalePingEnd;

        public void SetDefaults()
        {
            tickRate = 60;
            rollbackWindow = 60;
            checksumInterval = 60;
            crossplatformChecksum = true;
            
            deltaCompressInputs = true;
            inputDelayType = ClientInputDelayType.Fixed;
            fixedInputDelay = 2;
            variableInputDelayMin = 2;
            variableInputDelayMax = 5;
            variableInputDelayScalingStart = 100;
            variableInputDelayCorrectionLimit = 1;
            forceInputReplacementAfter = 8;

            timePackageSendRate = 4;
            correctionFrameLimit = 1;
            sessionStartWaitTime = 1;
            timescaleMinimum = 100;
            timescalePingStart = 100;
            timescalePingEnd = 300;
        }
        
        public void Serialize(NetWriter writer)
        {
            writer.WriteInt(tickRate);
            writer.WriteInt(rollbackWindow);
            writer.WriteInt(checksumInterval);
            writer.WriteBool(crossplatformChecksum);
            
            writer.WriteBool(deltaCompressInputs);
            writer.WriteByte((byte)inputDelayType);
            writer.WriteInt(fixedInputDelay);
            writer.WriteInt(variableInputDelayMin);
            writer.WriteInt(variableInputDelayMax);
            writer.WriteInt(variableInputDelayScalingStart);
            writer.WriteInt(variableInputDelayCorrectionLimit);
            writer.WriteInt(forceInputReplacementAfter);
            
            writer.WriteInt(timePackageSendRate);
            writer.WriteInt(correctionFrameLimit);
            writer.WriteInt(sessionStartWaitTime);
            writer.WriteInt(timescaleMinimum);
            writer.WriteInt(timescalePingStart);
            writer.WriteInt(timescalePingEnd);
        }

        public void Deserialize(NetReader reader)
        {
            tickRate = reader.GetInt();
            rollbackWindow = reader.GetInt();
            checksumInterval = reader.GetInt();
            crossplatformChecksum = reader.GetBool();
            
            deltaCompressInputs = reader.GetBool();
            inputDelayType = (ClientInputDelayType)reader.GetByte();
            fixedInputDelay = reader.GetInt();
            variableInputDelayMin = reader.GetInt();
            variableInputDelayMax = reader.GetInt();
            variableInputDelayScalingStart = reader.GetInt();
            variableInputDelayCorrectionLimit = reader.GetInt();
            forceInputReplacementAfter = reader.GetInt();
            
            timePackageSendRate = reader.GetInt();
            correctionFrameLimit = reader.GetInt();
            sessionStartWaitTime = reader.GetInt();
            timescaleMinimum = reader.GetInt();
            timescalePingStart = reader.GetInt();
            timescalePingEnd = reader.GetInt();
        }
    }
}