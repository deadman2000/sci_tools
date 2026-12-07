using SCI_Lib.Utils;
using System.IO;

namespace SCI_Lib.Resources.Picture
{
    public class PicHeader11
    {
        private int _offset;

        public ushort Size { get; set; }
        public byte NumPriorities { get; set; }
        public byte PriBandCount { get; set; }
        public byte CelCount { get; set; }
        public byte Unknown { get; set; }
        public ushort XVanish { get; set; }
        public ushort YVanish { get; set; }
        public ushort ViewAngle { get; set; }
        public uint VectorDataSize { get; set; }
        public uint VectorDataOffset { get; set; }
        public uint PriCelOffset { get; set; }
        public uint CtlCelOffset { get; set; }
        public uint PaletteOffset { get; set; }
        public uint CelHeaderOffset { get; set; }
        public uint Unknown2 { get; set; }

        public static PicHeader11 Read(Stream stream)
        {
            PicHeader11 h = new();
            h.ReadStream(stream);
            return h;
        }

        private void ReadStream(Stream stream)
        {
            Size = stream.ReadUShortLE();
            NumPriorities = stream.ReadB();
            PriBandCount = stream.ReadB();
            CelCount = stream.ReadB();
            Unknown = stream.ReadB();
            XVanish = stream.ReadUShortLE();
            YVanish = stream.ReadUShortLE();
            ViewAngle = stream.ReadUShortLE();
            VectorDataSize = stream.ReadUIntLE();
            VectorDataOffset = stream.ReadUIntLE();
            PriCelOffset = stream.ReadUIntLE();
            CtlCelOffset = stream.ReadUIntLE();
            PaletteOffset = stream.ReadUIntLE();
            CelHeaderOffset = stream.ReadUIntLE();
            Unknown2 = stream.ReadUIntLE();
        }

        public void Write(ByteBuilder bb)
        {
            _offset = bb.Position;
            bb.AddUShortLE(Size);      // 0
            bb.AddByte(NumPriorities); // 2
            bb.AddByte(PriBandCount);  // 3
            bb.AddByte(CelCount);      // 4
            bb.AddByte(Unknown);       // 5
            bb.AddUShortLE(XVanish);   // 6
            bb.AddUShortLE(YVanish);   // 8
            bb.AddUShortLE(ViewAngle); // 10
            bb.AddIntLE(VectorDataSize); // 12
            bb.AddIntLE(VectorDataOffset); // 16
            bb.AddIntLE(PriCelOffset);  // 20
            bb.AddIntLE(CtlCelOffset);  // 24
            bb.AddIntLE(PaletteOffset); // 28
            bb.AddIntLE(CelHeaderOffset); // 32
            bb.AddIntLE(Unknown2);  // 36
            // 40
        }

        internal void SetVectorPosition(ByteBuilder bb, int position)
        {
            bb.SetIntLE(_offset + 16, position);
        }

        internal void SetPalettePosition(ByteBuilder bb, int position)
        {
            bb.SetIntLE(_offset + 28, position);
        }

        internal void SetCellPosition(ByteBuilder bb, int position)
        {
            bb.SetIntLE(_offset + 32, position);
        }
    }
}
