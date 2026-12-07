using NUnit.Framework;
using NUnit.Framework.Legacy;
using SCI_Lib;
using SCI_Lib.Resources;
using SCI_Lib.Resources.Scripts;
using SCI_Lib.Resources.Scripts.Elements;
using SCI_Lib.Resources.Scripts.Sections;
using SCI_Lib.Resources.Scripts1;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tests
{
    public class ScriptsTest
    {
        [SetUp]
        public void Setup()
        {
        }

        private static void CheckPackage(SCIPackage package)
        {
            Parallel.ForEach(package.Scripts, res =>
            {
                var scr = res.GetScript();
                ClassicAssert.IsNotNull(scr);

                if (scr is Script s0)
                    CheckScriptValid(s0);
                else if (scr is Script1 s1)
                    CheckScriptValid(s1);
                else
                    throw new NotImplementedException();
            });
        }

        private static void CheckScriptValid(Script scr)
        {
            Parallel.ForEach(scr.Sections.OfType<RelocationSection>(), rel =>
            {
                foreach (var r in rel.Refs)
                {
                    var descr = $"Res: {scr.Resource} Ref at {r.Address:x4} Target: {r.TargetOffset:x4}";
                    ClassicAssert.IsNotNull(r.Reference, descr);
                    if (r.Reference is not BaseRef && r.Reference is not PropertyElement)
                        Assert.Fail(descr);
                }
            });
        }

        private static void CheckScriptValid(Script1 scr)
        {
            Parallel.ForEach(scr.Objects, obj =>
            {
                foreach (var m in obj.Methods)
                {
                    ClassicAssert.NotNull(m.Reference.Reference, $"Wrong method reference in {scr.Resource.Number} {m.Name}");
                }
            });
        }

        [Test]
        public void DisassembleConquest()
        {
            CheckPackage(Utils.LoadConquest());
        }

        [Test]
        public void DisassembleEQ()
        {
            CheckPackage(Utils.LoadEQ());
        }

        [Test]
        public void DisassembleQG()
        {
            CheckPackage(Utils.LoadQG());
        }

        [Test]
        public void DisassembleBA()
        {
            CheckPackage(Utils.LoadBA());
        }

        [Test]
        public void ParseAndBackConquest() => ParseAndBack(Utils.LoadConquest());

        [Test]
        public void ParseAndBackEQ() => ParseAndBack(Utils.LoadEQ());

        [Test]
        public void ParseAndBackQG() => ParseAndBack1(Utils.LoadQG());

        private static void ParseAndBack(SCIPackage package)
        {
            Parallel.ForEach(package.Scripts, res =>
            {
                var bytes = res.GetContent();
                var newbytes = res.GetScript().GetBytes();
                CollectionAssert.AreEqual(bytes, newbytes, $"Problem in {res.Number}");
            });
        }

        private static void ParseAndBack1(SCIPackage package)
        {
            Parallel.ForEach(package.Scripts, res =>
            {
                var resHeap = package.GetResource<ResHeap>(res.Number);

                var bytes = res.GetContent();
                var bytesH = resHeap.GetContent();

                var newbytes = res.GetScript().GetBytes();
                var newbytesH = resHeap.GetHeap().GetBytes();

                CollectionAssert.AreEqual(bytes, newbytes, $"Problem in script {res.Number}");
                CollectionAssert.AreEqual(bytesH, newbytesH, $"Problem in heap {res.Number}");
            });
        }

        [Test]
        public void SetAddressOnWrite()
        {
            SCIPackage package = Utils.LoadConquest();

            Parallel.ForEach(package.Scripts, r =>
            {
                var scr = r.GetScript() as Script;
                foreach (var e in scr.AllElements)
                    e.ResetAddress();

                scr.GetBytes();

                foreach (var e in scr.AllElements)
                    ClassicAssert.IsTrue(e.Address != 0, $"{e} is not set address");
            });
        }

        [Test]
        public void RefsLifeCycle()
        {
            SCIPackage package = Utils.LoadConquest();

            Parallel.ForEach(package.Scripts, res =>
            {
                var scr = res.GetScript() as Script;
                scr.GetBytes();

                foreach (var r in scr.AllRefs)
                {
                    var descr = $"{res} {r.Address:x4}";
                    ClassicAssert.IsTrue(r.IsSetup, descr);
                    ClassicAssert.IsTrue(r.IsWrited, descr);
                    ClassicAssert.IsTrue(r.IsOffsetWrited, descr);
                }
            });
        }

        [Test]
        public void StringLengthChangeKeepsWordAlignment()
        {
            CheckStringResize(Utils.LoadConquest());
            CheckStringResize(Utils.LoadEQ());
        }

        private static void CheckStringResize(SCIPackage package)
        {
            foreach (var res in package.Scripts)
            {
                var scr = res.GetScript() as Script;
                if (scr?.StringSection == null || scr.StringSection.Strings.Count == 0)
                    continue;

                var original = scr.StringSection.Strings.Select(s => s.Value).ToArray();
                scr.StringSection.Strings[0].Value = original[0] + "1";

                var data = scr.GetBytes();
                AssertSectionsWordAligned(data, $"{res.FileName} after +1");

                var again = new Script(res, data);
                var strings = again.StringSection.Strings.Select(s => s.Value).ToArray();
                // Хвостовой нулевой байт выравнивания при чтении становится пустой строкой.
                if (strings.Length == original.Length + 1 && strings[^1] == "")
                    strings = strings[..^1];

                ClassicAssert.AreEqual(original.Length, strings.Length, res.FileName);
                ClassicAssert.AreEqual(original[0] + "1", strings[0], res.FileName);
                for (int i = 1; i < original.Length; i++)
                    ClassicAssert.AreEqual(original[i], strings[i], $"{res.FileName} string {i}");

                foreach (var rel in again.Sections.OfType<RelocationSection>())
                {
                    foreach (var r in rel.Refs)
                        ClassicAssert.IsNotNull(r.Reference, $"{res.FileName} reloc @{r.Address:x4} -> {r.TargetOffset:x4}");
                }
            }
        }

        private static void AssertSectionsWordAligned(byte[] data, string label)
        {
            int i = 0;
            while (i + 4 <= data.Length)
            {
                ushort type = (ushort)(data[i] | (data[i + 1] << 8));
                ushort size = (ushort)(data[i + 2] | (data[i + 3] << 8));
                ClassicAssert.AreEqual(0, i & 1, $"{label} section @{i:x4} type {type}");
                if (type == 0 || size < 4)
                    break;
                ClassicAssert.AreEqual(0, size & 1, $"{label} section @{i:x4} type {type} size {size}");
                i += size;
            }
        }

        [Test]
        public void StringsRefs()
        {
            SCIPackage package = Utils.LoadConquest();
            var res = package.GetResource<ResScript>(0);
            var scr = res.GetScript() as Script;

            var names = scr.Get<ClassSection>().Select(c => c.Name).ToArray();

            var str = scr.StringSection.Strings[0];
            var oldValue = str.Value;
            str.Value += "1";

            var data = res.GetPatch();
            var newScr = new Script(res, data);
            var newNames = newScr.Get<ClassSection>().Select(c => c.Name).ToArray();

            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == oldValue) continue;
                ClassicAssert.AreEqual(names[i], newNames[i]);
            }
        }

        [Test]
        public void Script1StringsComeFromHeap()
        {
            var package = Utils.LoadQG();
            var any = false;

            foreach (var res in package.Scripts)
            {
                var scr = res.GetScript() as Script1;
                ClassicAssert.IsNotNull(scr, res.FileName);

                var fromScript = scr.AllStrings().Select(s => s.Value).ToArray();
                var fromHeap = scr.Heap.AllStrings().Select(s => s.Value).ToArray();
                CollectionAssert.AreEqual(fromHeap, fromScript, $"script {res.Number}");
                if (fromScript.Any(s => s.Length > 0))
                    any = true;
            }

            ClassicAssert.IsTrue(any);
        }

        [Test]
        public void Script1StringGrowthKeepsReference()
        {
            var package = Utils.LoadQG();

            foreach (var res in package.Scripts)
            {
                var scr = (Script1)res.GetScript();
                var op = scr.Operators.FirstOrDefault(o =>
                    o.Type is 0x72 or 0x74 &&
                    o.Arguments.OfType<BaseRef>().FirstOrDefault()?.Reference is StringConst s &&
                    !s.IsClassName &&
                    s.Value.Length > 3);
                if (op == null)
                    continue;

                var str = (StringConst)op.Arguments.OfType<BaseRef>().First().Reference;
                var updated = str.Value + " XXX";
                str.Value = updated;

                var scriptBytes = scr.GetBytes();
                var heapBytes = scr.Heap.GetBytes();

                var heapRes = package.GetResource<ResHeap>(res.Number);
                res.SetContent(scriptBytes);
                heapRes.SetContent(heapBytes);
                res.CleanCache();
                heapRes.CleanCache();

                var reloaded = (Script1)res.GetScript();
                var op2 = reloaded.Operators.First(o => o.Address == op.Address);
                var reloadedStr = op2.Arguments.OfType<BaseRef>().First().Reference as StringConst;

                ClassicAssert.IsNotNull(reloadedStr, $"script {res.Number}");
                ClassicAssert.AreEqual(updated, reloadedStr.Value);
                ClassicAssert.IsTrue(reloaded.AllStrings().Any(s => s.Value == updated));
                return;
            }

            Assert.Fail("No SCI1.1 string reference in QG scripts");
        }

        [Test]
        public void PepperScript110ContainsPrompt()
        {
            const string dir = @"D:\Dos\GAMES\Peppers_Adventures_in_Time";
            if (!Directory.Exists(dir))
                Assert.Ignore("Игра Pepper's Adventures in Time не найдена");

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var package = SCIPackage.Load(dir, Encoding.GetEncoding(437));
            var scr = (Script1)package.GetResource<ResScript>(110).GetScript();

            var prompt = scr.AllStrings().FirstOrDefault(s => s.Value == "What do you feel like doing?");
            ClassicAssert.IsNotNull(prompt);
            ClassicAssert.IsFalse(prompt.IsClassName);

            var referred = scr.Operators
                .Where(o => o.Type is 0x72 or 0x74)
                .Select(o => o.Arguments.OfType<BaseRef>().FirstOrDefault()?.Reference)
                .OfType<StringConst>()
                .Any(s => s.Value == "What do you feel like doing?");
            ClassicAssert.IsTrue(referred);

            var res = package.GetResource<ResScript>(110);
            var heapRes = package.GetResource<ResHeap>(110);
            CollectionAssert.AreEqual(res.GetContent(), scr.GetBytes(), "script 110");
            CollectionAssert.AreEqual(heapRes.GetContent(), scr.Heap.GetBytes(), "heap 110");

            const string updated = "What do you feel like doing now?";
            prompt.Value = updated;
            var scriptBytes = scr.GetBytes();
            var heapBytes = scr.Heap.GetBytes();
            res.SetContent(scriptBytes);
            heapRes.SetContent(heapBytes);
            res.CleanCache();
            heapRes.CleanCache();

            var reloaded = (Script1)res.GetScript();
            ClassicAssert.IsTrue(reloaded.AllStrings().Any(s => s.Value == updated));
            ClassicAssert.IsTrue(reloaded.Operators
                .Where(o => o.Type is 0x72 or 0x74)
                .Select(o => o.Arguments.OfType<BaseRef>().FirstOrDefault()?.Reference)
                .OfType<StringConst>()
                .Any(s => s.Value == updated));
        }
    }
}