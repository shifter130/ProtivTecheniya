using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ProtivTecheniya
{
    class Rulesetator
    {
        public static int jackpot;
        public static int ostatok;
        public static int decrspeed;
        public static bool freezeab;
        public static int atfreezefrom;
        public static int firstTimer;

        public static void RestoreRuleset() {
            Configurator Configurator = new Configurator();
            try
            {
                jackpot = Convert.ToInt32(Configurator.Read("jackpot"));
                ostatok = Convert.ToInt32(Configurator.Read("ostatok"));
                decrspeed = Convert.ToInt32(Configurator.Read("decrspeed"));
                freezeab = Convert.ToBoolean(Configurator.Read("freezeab"));
                atfreezefrom = Convert.ToInt32(Configurator.Read("atfreezefrom"));
                firstTimer = Convert.ToInt32(Configurator.Read("firstTimer"));
            }
            catch (FormatException ex) {
                Console.WriteLine("Конфигурация рулсетов повреждена. Восстановите параметры через настройки.");
                Console.WriteLine("Нажмите любую клавишу . . .");
                Console.ReadKey();
                Environment.Exit(1);
            }
            return;
        }

        //извините за тавтологию в названии следующего метода xd
        public static void SetRuleset()
        {
            Console.WriteLine("Введите номер рулсета, или любые данные для выода.");
            Console.WriteLine("1. 1 сезон (250/150/1/false/0/150)");
            Console.WriteLine("2. 1 сезон (новогодние) (600/300/2/false/0/150)");
            Console.WriteLine("3. 2 сезон (500/300/3/true/150/150)");
            Console.Write("Ваш выбор: ");
            var choice = Console.ReadLine();
            switch (choice) { 
                case "1":
                    Configurator.OverrideWrite("jackpot", "250");
                    Configurator.OverrideWrite("ostatok", "150");
                    Configurator.OverrideWrite("decrspeed", "1");
                    Configurator.OverrideWrite("freezeab", "false");
                    Configurator.OverrideWrite("atfreezefrom", "0");
                    Configurator.OverrideWrite("firstTimer", "150");
                    Configurator.OverrideWrite("rulesetname", "1 сезон");
                    Console.WriteLine("Перезапустите игру для применения настроек!");
                    break;
                case "2":
                    Configurator.OverrideWrite("jackpot", "600");
                    Configurator.OverrideWrite("ostatok", "300");
                    Configurator.OverrideWrite("decrspeed", "2");
                    Configurator.OverrideWrite("freezeab", "false");
                    Configurator.OverrideWrite("atfreezefrom", "0");
                    Configurator.OverrideWrite("firstTimer", "150");
                    Configurator.OverrideWrite("rulesetname", "1 сезон, новогодние");
                    Console.WriteLine("Перезапустите игру для применения настроек!");
                    break;
                case "3":
                    Configurator.OverrideWrite("jackpot", "500");
                    Configurator.OverrideWrite("ostatok", "300");
                    Configurator.OverrideWrite("decrspeed", "3");
                    Configurator.OverrideWrite("freezeab", "true");
                    Configurator.OverrideWrite("atfreezefrom", "150");
                    Configurator.OverrideWrite("firstTimer", "150");
                    Configurator.OverrideWrite("rulesetname", "2 сезон");
                    Console.WriteLine("Перезапустите игру для применения настроек!");
                    break;
                default:
                    Console.WriteLine("Неверный ввод, выходим в меню");
                    return;
            }
            return;
        }
    }
}
