using McMaster.Extensions.CommandLineUtils;
using SCI_Lib;
using SCI_Lib.Resources;
using SCI_Lib.Resources.Scripts;
using SCI_Lib.Resources.Scripts.Elements;
using SCI_Lib.Resources.Scripts1;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SCI_Tools
{
    abstract class PatchCommand : BaseCommand
    {
        [Option(Description = "Game directory", ShortName = "d", LongName = "dir")]
        [Required]
        public string GameDir { get; set; }

        private readonly HashSet<Resource> _changed = new();
        protected SCIPackage _translate;
        protected Dictionary<ushort, ushort[]> _wordsUsage;
        private readonly Dictionary<int, string[]> _heapStrings = new();

        protected override Task Execute()
        {
            _translate = SCIPackage.Load(GameDir);
            Patch();
            Save();
            return Task.CompletedTask;
        }

        protected abstract void Patch();

        protected void Changed(Resource res)
        {
            //if (res is ResScript && _translate.SeparateHeapResources)
            //_changed.Add(_translate.GetResource<ResHeap>(res.Number));
            _changed.Add(res);
        }

        protected void Save()
        {
            ApplyHeapPatches();

            foreach (var res in _changed)
            {
                Console.WriteLine($"Changed: {res}");
                res.SavePatch();
            }
            _changed.Clear();
            _wordsUsage = null;
        }

        protected void Commit()
        {
            if (_changed.Any())
            {
                Save();
                _translate = SCIPackage.Load(GameDir);
            }
        }

        #region Script

        protected void SetPushi(BaseScript scr, ushort addr, int val)
        {
            var op = scr.GetOperator(addr);
            if (op == null) return;
            if (op.Name != "pushi") throw new Exception();

            if (op.Arguments[0] is ShortArg s)
            {
                if (s.Value == val) return;
                s.Value = (short)val;
            }
            else if (op.Arguments[0] is ByteArg b)
            {
                if (b.Value == val) return;

                if (val > 127)
                {
                    op.Type = 0x38; // pushi W
                    op.Arguments[0] = new ShortArg(op, 0, (short)val);
                    Console.WriteLine($"Address shift in {scr.Resource.Number}.scr!");
                }
                else
                    b.Value = (byte)val;
            }
            else throw new Exception();

            Changed(scr.Resource);
        }

        protected void SetLdi(BaseScript scr, ushort addr, int val)
        {
            var op = scr.GetOperator(addr);
            if (op.Name != "ldi") throw new Exception();

            if (op.Arguments[0] is ShortArg s)
            {
                if (s.Value == val) return;
                s.Value = (short)val;
            }
            else if (op.Arguments[0] is ByteArg b)
            {
                if (b.Value == val) return;

                if (val > 127)
                {
                    op.Type = 0x34; // ldi W
                    op.Arguments[0] = new ShortArg(op, 0, (short)val);
                    Console.WriteLine($"Address shift in {scr.Resource.Number}.scr!");
                }
                else
                    b.Value = (byte)val;

                b.Value = (byte)val;
            }
            else throw new Exception();

            Changed(scr.Resource);
        }

        protected void SetProperty(BaseScript scr, IClass inst, string name, ushort value)
        {
            if (inst.GetProperty(name) != value)
            {
                inst.SetProperty(name, value);
                Changed(scr.Resource);
            }
        }

        protected void SetHeap(ushort num, int ind, string value)
        {
            var resScript = _translate.GetResource<ResScript>(num);
            var res = _translate.GetResource<ResHeap>(num);
            var scr = resScript.GetScript() as Script1;

            if (!_heapStrings.TryGetValue(num, out var strings))
            {
                strings = scr.Heap.Strings.Select(s => s.Value).ToArray();
                _heapStrings[num] = strings;
            }

            if (strings[ind] != value)
            {
                strings[ind] = value;
                Changed(res);
                Changed(resScript);
            }
        }

        protected void PrintHeap(ushort num)
        {
            var resScript = _translate.GetResource<ResScript>(num);
            var res = _translate.GetResource<ResHeap>(num);

            var strings = res.GetStrings();
            for (int i = 0; i < strings.Length; i++)
            {
                Console.WriteLine($"SetHeap({num}, {i}, \"\"); // {strings[i]}");
            }
        }

        private void ApplyHeapPatches()
        {
            foreach (var res in _changed.OfType<ResHeap>())
            {
                if (_heapStrings.TryGetValue(res.Number, out var strings))
                    res.SetStrings(strings);
            }
        }

        protected void PatchLocalVars(Script1 scr, int offset, ushort[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                var newValue = values[i];
                var v = scr.Heap.LocalVars[offset + i];
                if (v.Value != newValue)
                {
                    v.Value = newValue;
                    Changed(scr.Heap.Resource);
                }
            }
        }

        #endregion

        #region Messages

        protected void AddMessage(ResMessage res, byte noun, byte verb, byte cond, byte seq, byte talker)
        {
            var msgs = res.GetMessages();
            if (!msgs.Any(m => m.Noun == noun && m.Verb == verb && m.Cond == cond && m.Seq == seq))
            {
                msgs.Add(new MessageRecordV4(noun, verb, cond, seq, talker, "text"));
                Changed(res);
            }
        }

        protected void SetText(ResMessage res, int noun, int verb, int cond, int seq, int talker, string text)
        {
            var msgs = res.GetMessages();
            var msg = msgs.First(m => m.Noun == noun && m.Verb == verb && m.Cond == cond && m.Seq == seq);
            if (msg.Text.Equals(text))
                return;

            msg.Text = text;
            Changed(res);
        }
        #endregion
    }
}
