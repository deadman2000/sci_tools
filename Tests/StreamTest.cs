using NUnit.Framework;
using NUnit.Framework.Legacy;
using SCI_Lib.Utils;
using System.IO;

namespace Tests
{
    class StreamTest
    {
        [Test]
        public void IntTest()
        {
            const int V = 0x01020304;

            MemoryStream mem = new MemoryStream();
            mem.WriteIntLE(V);
            CollectionAssert.AreEqual(new byte[] { 0x04, 0x03, 0x02, 0x01 }, mem.ToArray());

            mem.Position = 0;
            var val = mem.ReadIntLE();

            ClassicAssert.AreEqual(V, val);
        }

        [Test]
        public void UShortLETest()
        {
            MemoryStream mem = new MemoryStream();
            mem.WriteUShortLE(0x1234);
            CollectionAssert.AreEqual(new byte[] { 0x34, 0x12 }, mem.ToArray());

            mem.Position = 0;
            var val = mem.ReadUShortLE();

            ClassicAssert.AreEqual(0x1234, val);
        }

        [Test]
        public void UShortBETest()
        {
            MemoryStream mem = new MemoryStream();
            mem.WriteUShortBE(0x1234);
            CollectionAssert.AreEqual(new byte[] { 0x12, 0x34 }, mem.ToArray());

            mem.Position = 0;
            var val = mem.ReadUShortBE();

            ClassicAssert.AreEqual(0x1234, val);
        }
    }
}
