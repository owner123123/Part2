using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modification
{
    internal class Program
    {
        //Исходный модуль для расчета зарплаты
        public class SalaryCalculator
        {
            // Метод для расчета базовой зарплаты без вычетов
            public double CalculateBaseSalary(double hours, double rate)
            {
                return hours * rate; // Возращаем произведение часов на ставку

            }
            public double CalculateNetSalary(double hours, double rate)
            {
                double gross = CalculateBaseSalary(hours, rate); // Получаем и записываем переменную зарплату до выечета налога
                double tax = gross * 0.13; // Вычисляем и записываем переменную такс налог 13%
                return gross-tax; // Возращаем чистую зарплату после вычета налога
            }
        }
        // Модифицированный модуль, добавляем премию и по этапный налог
        public class ModifiedSalaryCalculator : SalaryCalculator // Создаем новый класс, наследующий от salarycalc
        {
            // Переопределяем метод расчета зарплаты с учетом новых правил
            public new double CalculateNetSalary(double hours, double rate, double bonus = 0) // добавляется еще один параметр - премия
            {
                double gross = CalculateBaseSalary(hours,rate); // Базовая часть для расчета зп без налога
                gross += bonus; // Добавляем систему поэтапного налога
                double tax = 0;
                if (gross <= 25000)
                    tax = gross * 0.10;
                else
                    tax = 25000 * 0.10 + (gross - 25000) * 0.20; // 10% налога с первых 25 тысяч + 20% с остатка
                return gross - tax; // Возращаем чистую зп
            }
        }
        static void Main(string[] args)
        {
            //Тестирование исходного модуля
            SalaryCalculator oldCalc = new SalaryCalculator(); // Создаем экземпляр класса до модификации
            double oldNet = oldCalc.CalculateNetSalary(160, 250); // Считаем зп до модификации, 160 часов на 250 рублей
            Console.WriteLine($"Старая версия: { oldNet}"); // Отображение результата в консоль
            // Тестирование модифицированного модуля
            ModifiedSalaryCalculator newCalc = new ModifiedSalaryCalculator();
            double newNet = newCalc.CalculateNetSalary(160, 250, 3000);
            Console.WriteLine($"Новая версия: {newNet}"); // Выводим результаты модифицированного расчета
            // Демонстрация обратной совместимости(без премии)
            double noBonus = newCalc.CalculateBaseSalary(160, 250);
            Console.WriteLine($"Bez premi: {noBonus}");
        }
    }
}
