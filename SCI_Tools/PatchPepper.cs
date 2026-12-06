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

            PatchMessages211();

            Patch110();
            Patch610();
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
