using System;
using System.Linq;
using McMaster.Extensions.CommandLineUtils;
using SCI_Lib.Resources;
using SCI_Lib.Resources.Scripts;
using SCI_Lib.Resources.Scripts.Elements;
using SCI_Lib.Resources.Scripts.Sections;
using SCI_Lib.Resources.View;

namespace SCI_Tools
{
    // patch_colonel -d D:\Dos\GAMES\Laura_Bow_RUS
    // Русификация Colonel's Bequest
    [Command("patch_colonel", Description = "")]
    class PatchColonel : PatchCommand
    {
        protected override void Patch()
        {
            PatchScr14();
            PatchScr49();
            PatchScr63();
            PatchScr74();
            PatchScr246();
            PatchScr259();
            PatchScr277();
            PatchScr382();
            PatchScr385();
            PatchScr413();
            PatchScr777();
            PatchView184();
            PatchScr781();

            CBSkipButtonReplace(37, 'e');
            CBSkipButtonReplace(301);
            CBSkipButtonReplace(302);
            CBSkipButtonReplace(303);
            CBSkipButtonReplace(305);
            CBSkipButtonReplace(321);
            CBSkipButtonReplace(323);
            CBSkipButtonReplace(330);
            CBSkipButtonReplace(333);
            CBSkipButtonReplace(350);
            CBSkipButtonReplace(353);
            CBSkipButtonReplace(354);
        }

        private void PatchScr781()
        {
            var res = _translate.GetResource<ResScript>(781);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x82b);
            if (op == null || op.Name != "pushi") throw new Exception("PatchScr781 failed");

            if (op.GetByte(0) != 56)
            {
                op.SetByte(0, 56);
                Changed(res);
            }
        }

        private void PatchScr14()
        {
            // Исправление действия "осмотри веревку"
            var res = _translate.GetResource<ResScript>(14);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x4ad);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr14 failed");

            var r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset == 0x4ce)
            {
                r.TargetOffset = 0x4bb;
                r.SetupByOffset();
                Changed(res);
            }
        }

        private void PatchScr49()
        {
            // Исправление действия "осмотри бтльярдную" и пр.
            var res = _translate.GetResource<ResScript>(49);
            var scr = res.GetScript() as Script;

            foreach (var code in scr.Get<CodeSection>())
            {
                foreach (var op in code.Operators)
                {
                    if (op.Type == 0x67 && op.GetByte(0) == 0x20)
                    {
                        Console.WriteLine($"Patch room 49 at {op.Address:x04}");
                        op.SetByte(0, 0x1c);
                        Changed(res);
                    }
                }
            }
        }

        private void PatchScr63()
        {
            // Исправление действия "осмотри игрушки" в 3 акте
            var res = _translate.GetResource<ResScript>(63);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x3fb) ?? throw new Exception("PatchRoom63 failed");
            if (op.Name == "push0") return;
            if (op.Name != "push1") throw new Exception("PatchRoom63 failed");

            op.Type = 0x76;
            Changed(res);
        }

        private void PatchScr74()
        {
            // Исправление действия "выключи виктролу"
            var res = _translate.GetResource<ResScript>(74);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x178a);
            if (op == null || op.Name != "ldi") throw new Exception("PatchRoom74 failed");
            var val = op.GetByte(0);
            if (val != 40)
            {
                op.SetByte(0, 40);
                Changed(res);
            }
        }

        private void PatchScr246()
        {
            // Меняем ветвление условий, чтобы срабатывал запрос "пофлиртуй с дворецким"
            var res = _translate.GetResource<ResScript>(246);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x463);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr246 failed");

            var r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x4de) return;

            r.TargetOffset = 0x4f6;
            r.SetupByOffset();

            op = scr.GetOperator(0x4ce);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr246 failed");

            r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x529) return;

            r.TargetOffset = 0x4de;
            r.SetupByOffset();

            Changed(res);
        }

        private void PatchScr277()
        {
            // Меняем ветвление условий, чтобы срабатывал запрос "пофлиртуй с руди"
            var res = _translate.GetResource<ResScript>(277);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x4e0);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr277 failed");

            var r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x5d0) return;

            r.TargetOffset = 0x5e5;
            r.SetupByOffset();

            op = scr.GetOperator(0x563);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr277 failed");

            r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x5e5) return;

            r.TargetOffset = 0x5d0;
            r.SetupByOffset();

            Changed(res);
        }

        private void PatchScr259()
        {
            // Исправление действия "слушай руди"
            var res = _translate.GetResource<ResScript>(259);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0xd30) ?? throw new Exception("PatchScr259 failed");
            if (op.Name == "pushi") return;
            if (op.Name != "push2") throw new Exception("PatchScr259 failed");

            // заменяем оператор на pushi 3 
            op.Type = 0x39;
            op.Arguments.Clear();
            op.AddByte(3);

            // меняем на callb 1 6
            var op2 = scr.GetOperator(0xd36) ?? throw new Exception("PatchScr259 failed");
            op2.SetByte(1, 6);

            // Вставляем оператор push1
            op.InjectNext(0x78);

            Changed(res);
        }

        private void PatchScr382()
        {
            // Меняем ветвление условий, чтобы срабатывал запрос "пофлиртуй с дживсом"
            var res = _translate.GetResource<ResScript>(382);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0x5d9);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr382 failed");

            var r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x6b4) return;

            r.TargetOffset = 0x6c9;
            r.SetupByOffset();

            op = scr.GetOperator(0x6a4);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr382 failed");

            r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x6c9) return;

            r.TargetOffset = 0x6b4;
            r.SetupByOffset();

            Changed(res);
        }

        private void PatchScr385()
        {
            // Меняем ветвление условий, чтобы срабатывал запрос "пофлиртуй с руди"
            var res = _translate.GetResource<ResScript>(385);
            var scr = res.GetScript() as Script;

            var op = scr.GetOperator(0xe4);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr385 failed");

            var r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x17a) return;

            r.TargetOffset = 0x18f;
            r.SetupByOffset();

            op = scr.GetOperator(0x16a);
            if (op == null || op.Name != "bnt") throw new Exception("PatchScr385 failed");

            r = op.Arguments[0] as RelativeWordRef;
            if (r.TargetOffset != 0x18f) throw new Exception("PatchScr385 failed");

            r.TargetOffset = 0x17a;
            r.SetupByOffset();

            Changed(res);
        }

        private void PatchScr413()
        {
            // дай <предмет> <кому-то>
            var res = _translate.GetResource<ResScript>(413);
            var scr = res.GetScript() as Script;
            var saidSection = scr.Get<SaidSection>().First();
            for (int i = 57; i <= 80; i++)
            {
                var said = saidSection.Saids[i].ToString();
                if (said.StartsWith('<'))
                {
                    if (saidSection.Saids[i].Set("/" + said))
                        Changed(res);
                }
            }
        }

        private ushort _lofsaAddr = 0xF000;

        private void PatchScr777()
        {
            // Смещаем капли крови
            var res = _translate.GetResource<ResScript>(777);
            var scr = res.GetScript() as Script;
            var drip1 = scr.Get<ClassSection>().First(c => c.Name == "Drip1");
            if (drip1.Properties[4].Value != 165)
            {
                drip1.Properties[4].Value = 165; // Y
                drip1.Properties[5].Value = 41;  // X

                var drip3 = scr.Get<ClassSection>().First(c => c.Name == "Drip3");
                drip3.Properties[4].Value = 164; // Y
                drip3.Properties[5].Value = 295; // X

                Changed(res);
            }

            // DOS рисует cel только до 255 пикселей. Правые половины — клоны
            // Title (цикл 2) и Blood (цикл 3) в свободных локалах 0x3e и 0x3f.
            if (scr.Get<CodeSection>().Any(code => code.Operators.Any(op => op.Type == 0xa3 && op.GetByte(0) == 0x3f)))
            {
                // callk берёт argc отдельным словом под аргументами. Без push1
                // Clone читает мусор и DOS показывает Oops.
                if (RepairCloneArgc(scr) || scr.Get<CodeSection>().Any(c => (c.Size & 1) != 0))
                    Changed(res);
                return;
            }

            var locals = scr.Get<LocalVariablesSection>().First();
            if (locals.Count != 63)
                throw new Exception($"PatchScr777: locals {locals.Count}");
            locals.Add(0);

            var blood = scr.Get<ClassSection>().First(c => c.Name == "Blood").Properties[0];
            var title = scr.Get<ClassSection>().First(c => c.Name == "Title").Properties[0];

            var bloodInit = Require(scr, 0x91, 0x4a, 0x0a);
            EmitClone(bloodInit, scr, blood, 0x3e, 3, init: true);

            var titleBranch = Require(scr, 0x444, 0x30, null);
            EmitClone(titleBranch, scr, title, 0x3f, 2, init: false);

            var titlePush = Require(scr, 0x44d, 0x36, null);
            var extra = titlePush.InjectNext(0x39, (byte)0x61); // pushi add
            extra = extra.InjectNext(0x78);                     // push1
            extra.InjectNext(0x8b, (byte)0x3f);                 // lsl TitleR

            var titleSend = Require(scr, 0x458, 0x4a, 0x10);
            titleSend.SetByte(0, 0x16);

            var bloodCel = Require(scr, 0x4a3, 0x4a, 0x06);
            var cel = bloodCel.InjectNext(0x39, (byte)0x07); // pushi cel
            cel = cel.InjectNext(0x78);                      // push1
            cel = cel.InjectNext(0x8b, (byte)0x3d);          // lsl local61
            cel = cel.InjectNext(0x83, (byte)0x3e);          // lal BloodR
            cel.InjectNext(0x4a, (byte)0x06);                // send 6

            var bloodLast = Require(scr, 0x4da, 0x4a, 0x0a);
            var last = bloodLast.InjectNext(0x39, (byte)0x07); // pushi cel
            last = last.InjectNext(0x78);                      // push1
            last = last.InjectNext(0x39, (byte)9);             // pushi 9
            last = last.InjectNext(0x38, (ushort)0x00c6);      // pushi stopUpd
            last = last.InjectNext(0x76);                      // push0
            last = last.InjectNext(0x83, (byte)0x3e);          // lal BloodR
            last.InjectNext(0x4a, (byte)0x0a);                 // send 10

            Changed(res);
        }

        private static Code Require(Script scr, ushort addr, byte type, byte? arg)
        {
            var op = scr.GetOperator(addr) ?? throw new Exception($"PatchScr777: нет оператора {addr:x4}");
            if (op.Type != type)
                throw new Exception($"PatchScr777: {addr:x4} это {op.Type:x2}, ждали {type:x2}");
            if (arg != null && op.GetByte(0) != arg.Value)
                throw new Exception($"PatchScr777: {addr:x4} аргумент {op.GetByte(0):x2}, ждали {arg:x2}");
            return op;
        }

        private void EmitClone(Code after, Script scr, PropertyElement species, byte local, byte loop, bool init)
        {
            after = after.InjectNext(0x78);                         // push1 — argc для callk
            after = after.InjectNext(0x72, Lofsa(scr, species));
            after = after.InjectNext(0x36);                         // push
            after = after.InjectNext(0x43, (byte)4, (byte)2);       // callk Clone, 2
            after = after.InjectNext(0xa3, local);                  // sal local
            after = after.InjectNext(0x39, (byte)0x06);             // pushi loop
            after = after.InjectNext(0x78);                         // push1
            after = after.InjectNext(0x39, loop);
            if (init)
            {
                after = after.InjectNext(0x39, (byte)0x57);         // pushi init
                after = after.InjectNext(0x76);                     // push0
            }
            after = after.InjectNext(0x83, local);                  // lal local
            after.InjectNext(0x4a, (byte)(init ? 0x0a : 0x06));
        }

        private static bool RepairCloneArgc(Script scr)
        {
            var sites = new System.Collections.Generic.List<Code>();
            foreach (var code in scr.Get<CodeSection>())
            {
                foreach (var op in code.Operators)
                {
                    if (op.Type != 0x43 || op.GetByte(0) != 4)
                        continue;
                    var push = op.Prev;
                    var lofsa = push?.Prev;
                    if (push?.Type != 0x36 || lofsa?.Type != 0x72)
                        throw new Exception("PatchScr777: Clone без lofsa/push");
                    if (lofsa.Prev?.Type == 0x78)
                        continue;
                    sites.Add(lofsa);
                }
            }

            foreach (var lofsa in sites)
                lofsa.Prev.InjectNext(0x78);
            return sites.Count > 0;
        }

        private RelativeWordRef Lofsa(Script scr, PropertyElement prop)
        {
            var rel = new RelativeWordRef(scr, _lofsaAddr, false, 0) { Reference = prop };
            _lofsaAddr += 2;
            return rel;
        }

        private void PatchView184()
        {
            var res = _translate.GetResource<ResView>(184);
            var view = res.GetView();
            if (view.Loops.All(l => l.Cells.All(c => c.Width <= 255)))
                return;
            if (view.Loops.Count != 2 || view.Loops[0].Cells.Count != 1 || view.Loops[1].Cells.Count != 10)
                throw new Exception("view.184: неожиданное число циклов или кадров");

            view.Loops.Add(SplitLoop(view.Loops[0]));
            view.Loops.Add(SplitLoop(view.Loops[1]));
            res.SetView(view);
            Changed(res);
        }

        private static Loop SplitLoop(Loop loop)
        {
            var right = new Loop();
            foreach (var cel in loop.Cells)
            {
                if (cel.Width <= 255)
                {
                    right.Cells.Add(TransparentCel(cel));
                    continue;
                }

                int width = cel.Width;
                int leftW = width / 2;
                int rightW = width - leftW;
                int dx = (sbyte)(byte)cel.X;
                int leftEdge = dx - (width >> 1);
                int dxLeft = leftEdge + (leftW >> 1);
                int dxRight = leftEdge + leftW + (rightW >> 1);
                if (leftW > 255 || rightW > 255 || dxLeft is < -128 or > 127 || dxRight is < -128 or > 127)
                    throw new Exception($"view.184: кадр {width}x{cel.Height} не режется");
                if (cel.Pixels.Length != width * cel.Height)
                    throw new Exception("view.184: длина пикселей не сходится с размером");

                var rightCel = new Cell(cel.Package, cel.Palette)
                {
                    Width = (ushort)rightW,
                    Height = cel.Height,
                    X = (short)dxRight,
                    Y = cel.Y,
                    TransparentColor = cel.TransparentColor,
                    Pixels = Cut(cel, leftW, rightW)
                };
                cel.Pixels = Cut(cel, 0, leftW);
                cel.Width = (ushort)leftW;
                cel.X = (short)dxLeft;
                right.Cells.Add(rightCel);
            }
            return right;
        }

        private static byte[] Cut(Cell cel, int x0, int width)
        {
            var pixels = new byte[width * cel.Height];
            for (int y = 0; y < cel.Height; y++)
                Array.Copy(cel.Pixels, y * cel.Width + x0, pixels, y * width, width);
            return pixels;
        }

        private static Cell TransparentCel(Cell src) => new(src.Package, src.Palette)
        {
            Width = 1,
            Height = 1,
            X = 0,
            Y = src.Y,
            TransparentColor = src.TransparentColor,
            Pixels = new byte[] { src.TransparentColor }
        };

        private void CBSkipButtonReplace(ushort scriptNum, char sym = 's')
        {
            var srcKey = (byte)sym;
            // script.301   036a:35 73              ldi 73
            var res = _translate.GetResource<ResScript>(scriptNum);
            var scr = res.GetScript() as Script;
            bool found = false;
            foreach (var codeSec in scr.Get<CodeSection>())
            {
                var op = codeSec.Operators.Find(o => o.Name == "ldi" &&
                    (o.Arguments[0] is ByteArg b && b.Value == srcKey ||
                     o.Arguments[0] is ShortArg s && s.Value == srcKey));
                if (op != null)
                {
                    if (op.Arguments[0] is ShortArg)
                        op.SetShort(0, 32);
                    else
                        op.SetByte(0, 32);
                    found = true;
                }
            }
            if (found)
                Changed(res);
        }

    }
}
