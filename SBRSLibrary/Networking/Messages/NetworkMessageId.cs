// https://github.com/MirrorNetworking/Mirror/blob/master/Assets/Mirror/Core/NetworkMessages.cs

using SBRSLibrary.Core;

namespace SBRSLibrary.Messages
{
    // for performance, we (ab)use c# generics to cache the message id in a static field
    // this is significantly faster than doing the computation at runtime or looking up cached results via Dictionary
    // generic classes have separate static fields per type specification
    public static class NetworkMessageId<T> where T : struct, INetworkMessage
    {
        // automated message id from type hash.
        // platform independent via stable hashcode.
        // => convenient so we don't need to track messageIds across projects
        // => addons can work with each other without knowing their ids before
        // => 2 bytes is enough to avoid collisions.
        //    registering a messageId twice will log a warning anyway.
        public static readonly ushort Id = CalculateId();

        // Gets the 32bit fnv1a hash
        // To get it down to 16bit but still reduce hash collisions we cant just cast it to ushort
        // Instead we take the highest 16bits of the 32bit hash and fold them with xor into the lower 16bits
        // This will create a more uniform 16bit hash, the method is described in:
        // http://www.isthe.com/chongo/tech/comp/fnv/ in section "Changing the FNV hash size - xor-folding"
        static ushort CalculateId() => typeof(T).FullName.GetStableHashCode16();
    }
}