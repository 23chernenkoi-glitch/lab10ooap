using System;
using System.Text;

namespace Lab10_Variant2_TemplateMethod
{
    // ==========================================
    // 1. АБСТРАКТНИЙ КЛАС (Abstract Class)
    // ==========================================
    public abstract class HouseBuilder
    {
        // ШАБЛОННИЙ МЕТОД - визначає скелет алгоритму
        public void BuildHouse()
        {
            Console.WriteLine($"--- Початок будівництва проекту: {this.GetType().Name} ---");
            BuildFoundation();
            BuildWalls();
            BuildFloors();

            // Опціональні кроки (гачки)
            if (CustomerWantsGarage()) AddGarage();
            if (CustomerWantsVeranda()) AddVeranda();
            if (CustomerWantsBalcony()) AddBalcony();
            if (CustomerWantsMansard()) AddMansard();

            BuildRoof();
            Console.WriteLine("--- Будинок готовий! ---\n");
        }

        // Обов'язкові методи (спільні для всіх)
        private void BuildFoundation() => Console.WriteLine("1. Заливка міцного фундаменту.");
        private void BuildWalls() => Console.WriteLine("2. Зведення капітальних стін.");
        private void BuildFloors() => Console.WriteLine("3. Монтаж перекриття двох поверхів.");
        private void BuildRoof() => Console.WriteLine("Останній етап: Монтаж покрівлі.");

        // Методи, які підкласи ПОВИННІ або МОЖУТЬ реалізувати
        protected virtual void AddGarage() { }
        protected virtual void AddVeranda() { }
        protected virtual void AddBalcony() { }
        protected virtual void AddMansard() { }

        // "Гачки" (Hooks) - за замовчуванням повертають false
        protected virtual bool CustomerWantsGarage() => false;
        protected virtual bool CustomerWantsVeranda() => false;
        protected virtual bool CustomerWantsBalcony() => false;
        protected virtual bool CustomerWantsMansard() => false;
    }

    // ==========================================
    // 2. КОНКРЕТНІ КЛАСИ (Concrete Classes)
    // ==========================================

    // Класичний проект (тільки базовий будинок)
    public class ClassicHouse : HouseBuilder
    {
        // Не перевизначаємо гачки, тому будується лише база
    }

    // Будинок з гаражем та мансардою
    public class FamilyHouse : HouseBuilder
    {
        protected override bool CustomerWantsGarage() => true;
        protected override void AddGarage() => Console.WriteLine(" + Додано: Просторий гараж на 2 авто.");

        protected override bool CustomerWantsMansard() => true;
        protected override void AddMansard() => Console.WriteLine(" + Додано: Затишна мансарда на даху.");
    }

    // Люкс-проект з усіма можливими опціями
    public class LuxuryVilla : HouseBuilder
    {
        protected override bool CustomerWantsGarage() => true;
        protected override void AddGarage() => Console.WriteLine(" + Додано: Гараж з автоматичними воротами.");

        protected override bool CustomerWantsBalcony() => true;
        protected override void AddBalcony() => Console.WriteLine(" + Додано: Два панорамних балкони.");

        protected override bool CustomerWantsVeranda() => true;
        protected override void AddVeranda() => Console.WriteLine(" + Додано: Літня веранда для відпочинку.");

        protected override bool CustomerWantsMansard() => true;
        protected override void AddMansard() => Console.WriteLine(" + Додано: Скляна мансарда.");
    }

    // ==========================================
    // 3. КЛІЄНТ (Client)
    // ==========================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Лабораторна робота №10. Варіант 2 (Template Method - Будівництво)\n");

            // 1. Будуємо класичний будинок
            HouseBuilder classic = new ClassicHouse();
            classic.BuildHouse();

            // 2. Будуємо сімейний будинок (з гаражем та мансардою)
            HouseBuilder family = new FamilyHouse();
            family.BuildHouse();

            // 3. Будуємо віллу люкс
            HouseBuilder luxury = new LuxuryVilla();
            luxury.BuildHouse();

            Console.ReadKey();
        }
    }
}
