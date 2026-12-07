using NUnit.Framework;
using SCI_Lib.Utils;

namespace Tests
{
    public class ByteBuilderTest
    {
        [Test]
        public void AddLittleEndianValues()
        {
            var bb = new ByteBuilder();
            bb.AddUShortLE(0x1234);
            bb.AddShortLE(unchecked((short)0x89AB));
            bb.AddIntLE(unchecked((int)0x89ABCDEF));
            bb.AddIntLE(0x89ABCDEFu);
            bb.AddThreeBytesLE(0x123456);

            Assert.That(bb.GetArray(), Is.EqualTo(new byte[] {
                0x34, 0x12, 0xAB, 0x89,
                0xEF, 0xCD, 0xAB, 0x89, 0xEF, 0xCD, 0xAB, 0x89,
                0x56, 0x34, 0x12
            }));
        }

        [Test]
        public void AddBigEndianValues()
        {
            var bb = new ByteBuilder();
            bb.AddUShortBE(0x1234);
            bb.AddShortBE(unchecked((short)0x89AB));
            bb.AddThreeBytesBE(0x123456);

            Assert.That(bb.GetArray(), Is.EqualTo(new byte[] {
                0x12, 0x34, 0x89, 0xAB, 0x12, 0x34, 0x56
            }));
        }

        [Test]
        public void SetLittleEndianValuesPreservesSurroundingBytes()
        {
            var bb = new ByteBuilder();
            bb.AddBytes(new byte[] { 0xFF, 0, 0, 0, 0, 0, 0, 0, 0, 0xEE });
            bb.SetUShortLE(1, 0x1234);
            bb.SetShortLE(3, unchecked((short)0x89AB));
            bb.SetIntLE(5, unchecked((int)0x89ABCDEF));

            Assert.That(bb.GetArray(), Is.EqualTo(new byte[] {
                0xFF, 0x34, 0x12, 0xAB, 0x89, 0xEF, 0xCD, 0xAB, 0x89, 0xEE
            }));
            Assert.That(bb.Position, Is.EqualTo(10));
        }
    }
}
