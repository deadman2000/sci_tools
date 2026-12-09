using System;
using System.Linq;
using McMaster.Extensions.CommandLineUtils;
using SCI_Lib.Resources;
using SCI_Lib.Resources.Scripts1;

namespace SCI_Tools
{
    // Русификация Pepper's Adventures in Time
    [Command("patch_pepper", Description = "")]
    internal class PatchPepper : PatchCommand
    {
        protected override void Patch()
        {
            TranslateMessages601();
            TranslateMessages602();
            TranslateMessages603();
            TranslateMessages604();
            TranslateMessages605();

            PatchMessageSequenceGap(210, 14, 85, 118, 3); // 1, 2, 4 -> 1, 2, 3.
            PatchMessages211();
            PatchMessageSequenceGap(230, 18, 85, 129, 2); // 1, 4 -> 1, 2.

            Patch110();
            Patch610();
            Patch894();
            PatchMessageChains();
        }

        private void Patch110()
        {
            // Кнопки меню на титульном экране
            var res = _translate.GetResource<ResScript>(110);
            var scr = res.GetScript() as Script1;

            SetPushi(scr, 0x1613, 0x1a + 10); // X кнопки АКТ II
            SetPushi(scr, 0x1624, 0x28 + 10); // X кнопки АКТ III
            SetPushi(scr, 0x1635, 0x36 + 10); // X кнопки АКТ IV
            SetPushi(scr, 0x1646, 0x44 + 10); // X кнопки АКТ V
            SetPushi(scr, 0x1657, 0x5b + 10); // X кнопки АКТ VI
        }

        private void Patch610()
        {
            // Кнопки в окне проигрыша
            var res = _translate.GetResource<ResScript>(610);
            var scr = res.GetScript() as Script1;
            SetPushi(scr, 0x033a, 200 + 10); // Ширина
            SetPushi(scr, 0x0361, 70 + 29); // Загрузить X
            SetPushi(scr, 0x0370, 125 + 41); // Выйти X
        }

        private void Patch894()
        {
            // TWInvItem::doVerb: (gMessager say: noun theVerb 0 1 0 894).
            // Явный seq=1 включает oneOnly и обрывает описание Special Edition
            // (noun=64, verb=6) после первой из семи страниц. seq=0 читает всю цепочку.
            var res = _translate.GetResource<ResScript>(894);
            var scr = (Script1)res.GetScript();
            var op = scr.GetOperator(0x01ef);
            if (op?.Type == 0x76) return; // Уже заменено на push0.
            if (op?.Type != 0x78)
                throw new InvalidOperationException("Unexpected TWInvItem::doVerb code at 894.scr:01ef");

            op.Type = 0x76; // push1 -> push0, без изменения адресов.
            Changed(res);
        }

        private void PatchMessageChains()
        {
            // Последние вызовы в сценах: сохраняем начальный seq и callback self,
            // но включаем пропущенную заключительную реплику в диапазон.
            ExtendMessageRange(120, 0x15bc, 6, 7);   // 17/7/0: Пеппер остаётся с Клыком.
            AddMessageRange(120, 0x2fdb, 0x2fe2, 5, 2, 3); // 6/7/7: миссис О'Брайен.
            ExtendMessageRange(310, 0x13dc, 12, 13); // 33/0/16: Бен зовёт в кабинет.
            ExtendMessageRange(320, 0x2298, 11, 12); // 8/85/12: пожелание удачи.
            AddMessageRange(350, 0x095c, 0x0963, 5, 7, 8); // 8/7/0: спасибо за нить.
            ExtendMessageRange(380, 0x0a86, 6, 7);   // 20/0/29: «Вот блин…».
            AddMessageRange(382, 0x1ebc, 0x1ec3, 6, 2, 3); // 380.msg, 19/7/1.
        }

        private void ExtendMessageRange(ushort number, ushort address, byte oldEnd, byte newEnd)
        {
            var scr = (Script1)_translate.GetResource<ResScript>(number).GetScript();
            var op = scr.GetOperator(address);
            if (op?.Type != 0x39 || (op.GetByte(0) != oldEnd && op.GetByte(0) != newEnd))
                throw new InvalidOperationException($"Unexpected message range at {number}.scr:{address:x4}");
            SetPushi(scr, address, newEnd);
        }

        private void AddMessageRange(ushort number, ushort countAddress, ushort seqAddress,
            byte oldCount, byte first, byte last)
        {
            var res = _translate.GetResource<ResScript>(number);
            var scr = (Script1)res.GetScript();
            var count = scr.GetOperator(countAddress);
            var seq = scr.GetOperator(seqAddress);
            bool patched = count?.Type == 0x39 && count.GetByte(0) == oldCount + 1;
            bool validSequence = first == 2
                ? seq?.Type == 0x7a
                : seq?.Type == 0x39 && seq.GetByte(0) == first;
            if (count?.Type != 0x39 || (!patched && count.GetByte(0) != oldCount) || !validSequence)
                throw new InvalidOperationException($"Unexpected message call at {number}.scr:{countAddress:x4}");

            var caller = seq.Next;
            if (patched)
            {
                if (caller?.Type != 0x39 || caller.GetByte(0) != last)
                    throw new InvalidOperationException($"Unexpected last sequence in {number}.scr");
                caller = caller.Next;
            }
            var receiver = caller?.Next;
            // Шестой исходный аргумент в 382.scr — номер ресурса сообщений 380.
            if (oldCount == 6)
            {
                if (receiver?.Type != 0x38 || receiver.GetShort(0) != 380)
                    throw new InvalidOperationException($"Unexpected message module in {number}.scr");
                receiver = receiver.Next;
            }
            var send = receiver?.Next;
            int argumentCount = oldCount + (patched ? 1 : 0);
            if (caller?.Type != 0x7c || receiver?.Type != 0x81 || receiver.GetByte(0) != 0x5b
                || send?.Type != 0x4a || send.GetByte(0) != (argumentCount + 2) * 2)
                throw new InvalidOperationException($"Unexpected Messager.say frame in {number}.scr");
            if (patched) return;

            // say: noun verb cond first self [module]
            // -> say: noun verb cond first last self [module].
            count.SetByte(0, (byte)(oldCount + 1));
            seq.InjectNext(0x39, last); // pushi last
            send.SetByte(0, (byte)((oldCount + 3) * 2));
            Changed(res);
        }

        private void TranslateMessages601()
        {
            var res = _translate.GetResource<ResMessage>(601);
            SetText(res, noun: 2, verb: 0, cond: 2, seq: 1, talker: 99, "Колоколе Свободы?");
            SetText(res, noun: 5, verb: 0, cond: 2, seq: 1, talker: 99, "Ричарда?");
            SetText(res, noun: 11, verb: 0, cond: 2, seq: 1, talker: 99, "Гербовому сбору?");
        }

        private void TranslateMessages602()
        {
            var res = _translate.GetResource<ResMessage>(602);
            SetText(res, noun: 10, verb: 133, cond: 2, seq: 1, talker: 99, "дороги.");
        }

        private void TranslateMessages603()
        {
            var res = _translate.GetResource<ResMessage>(603);
            SetText(res, noun: 2, verb: 0, cond: 2, seq: 1, talker: 99, "банка?");
            SetText(res, noun: 1, verb: 133, cond: 2, seq: 1, talker: 99, "генератор.");
            SetText(res, noun: 4, verb: 131, cond: 2, seq: 1, talker: 99, "плавания.");
            SetText(res, noun: 7, verb: 131, cond: 2, seq: 1, talker: 99, "продавался фруктовый лёд.");
        }

        private void TranslateMessages604()
        {
            var res = _translate.GetResource<ResMessage>(604);
            SetText(res, noun: 7, verb: 131, cond: 2, seq: 1, talker: 99, "службы.");
        }

        private void TranslateMessages605()
        {
            var res = _translate.GetResource<ResMessage>(605);
            SetText(res, noun: 13, verb: 132, cond: 2, seq: 1, talker: 99, "Крокетта.");
        }

        private void PatchMessageSequenceGap(ushort number, byte noun, byte verb, byte cond, byte last)
        {
            // В этих двух диалогах заключительная реплика ошибочно имеет seq=4.
            // Message msgNEXT останавливается на отсутствующем номере перед ней.
            var res = _translate.GetResource<ResMessage>(number);
            var chain = res.GetMessages()
                .Where(m => m.Noun == noun && m.Verb == verb && m.Cond == cond)
                .OrderBy(m => m.Seq).ToArray();
            if (chain.Length != last
                || !chain.Take(last - 1).Select(m => (int)m.Seq).SequenceEqual(Enumerable.Range(1, last - 1))
                || (chain[^1].Seq != 4 && chain[^1].Seq != last))
                throw new InvalidOperationException($"Unexpected message sequence in {number}.msg: {noun}/{verb}/{cond}");
            if (chain[^1].Seq == last) return;

            chain[^1].Seq = last;
            Changed(res);
        }

        private void PatchMessages211()
        {
            // Фикс порядка сообщений
            var res = _translate.GetResource<ResMessage>(211);
            var messages = res.GetMessages();
            if (messages[27].Seq != 6)
            {
                messages[27].Seq = 6;
                messages[28].Seq = 7;
                Changed(res);
            }
        }
    }
}
