using McMaster.Extensions.CommandLineUtils;
using SCI_Lib.Resources;
using SCI_Lib.Resources.Scripts;
using SCI_Lib.Resources.Scripts.Elements;
using SCI_Lib.Resources.Scripts.Sections;
using System;
using System.Linq;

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

        private void PatchScr777()
        {
            // Смещаем капли крови
            var res = _translate.GetResource<ResScript>(777);
            var scr = res.GetScript() as Script;
            var drip1 = scr.Get<ClassSection>().First(c => c.Name == "Drip1");
            if (drip1.Properties[4].Value == 165) return;

            drip1.Properties[4].Value = 165; // Y
            drip1.Properties[5].Value = 41;  // X

            var drip3 = scr.Get<ClassSection>().First(c => c.Name == "Drip3");
            drip3.Properties[4].Value = 164; // Y
            drip3.Properties[5].Value = 295; // X

            Changed(res);
        }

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
