using System;
using System.Collections.Generic;

namespace WpfApp1
{
    public static class Расписание
    {
        public static int часНачала = 9;
        public static int часКонца = 17;
        public static int шагМинут = 30;
        public static bool запретитьДвойнуюЗапись = true;

        public static List<string> ПолучитьСлоты()
        {
            List<string> слоты = new List<string>();
            int шаг = шагМинут > 0 ? шагМинут : 30;
            TimeSpan тек = new TimeSpan(часНачала, 0, 0);
            TimeSpan конец = new TimeSpan(часКонца, 0, 0);
            while (тек < конец)
            {
                слоты.Add(тек.ToString(@"hh\:mm"));
                тек = тек.Add(TimeSpan.FromMinutes(шаг));
            }
            return слоты;
        }
    }
}
