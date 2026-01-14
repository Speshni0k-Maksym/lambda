namespace lambda
{
    using System;

    class CoffeeMachine
    {
        public delegate void CoffeeNotification(string message);

        public event CoffeeNotification OnCoffeeMaking;

        private void Notify(string message)
        {
            OnCoffeeMaking?.Invoke(message);
        }

        public void MakeCoffee(string coffeeType, Action<string> notificationCallback)
        {
            notificationCallback($"Починаємо готування {coffeeType}...");
            System.Threading.Thread.Sleep(1000);

            notificationCallback($"Змішуємо інгредієнти для {coffeeType}...");
            System.Threading.Thread.Sleep(1500);

            notificationCallback($"Нагріваємо воду...");
            System.Threading.Thread.Sleep(2000);

            notificationCallback($"Заварюємо {coffeeType}...");
            System.Threading.Thread.Sleep(2500);

            notificationCallback($"Напій {coffeeType} готовий! Смачного!");
        }

        public void MakeCoffeeWithEvent(string coffeeType)
        {
            Notify($"Починаємо готування {coffeeType}...");
            System.Threading.Thread.Sleep(1000);

            Notify($"Змішуємо інгредієнти для {coffeeType}...");
            System.Threading.Thread.Sleep(1500);

            Notify($"Нагріваємо воду...");
            System.Threading.Thread.Sleep(2000);

            Notify($"Заварюємо {coffeeType}...");
            System.Threading.Thread.Sleep(2500);

            Notify($"Напій {coffeeType} готовий! Смачного!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CoffeeMachine machine = new CoffeeMachine();

            Console.WriteLine("=== Приготування кави з лямбда-виразом ===");

            Action<string> notify = (message) =>
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
            };

            machine.MakeCoffee("Еспресо", notify);

            Console.WriteLine("\n=== Приготування кави з подією ===");

            machine.OnCoffeeMaking += (message) =>
            {
                Console.WriteLine($"[ПОДІЯ] {DateTime.Now:HH:mm:ss} {message}");
            };

            machine.MakeCoffeeWithEvent("Капучино");

            Console.WriteLine("\n=== Приготування кави з різними лямбда-виразами ===");

            Action<string> fancyNotify = (msg) =>
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"✨ {msg} ✨");
                Console.ResetColor();
            };

            machine.MakeCoffee("Латте", fancyNotify);

            Console.WriteLine("\n=== Приготування декількох напоїв ===");

            string[] coffees = { "Американо", "Мокко", "Флет-Вайт" };

            foreach (var coffee in coffees)
            {
                Console.WriteLine($"\nГотуємо {coffee}:");
                machine.MakeCoffee(coffee, (m) => Console.WriteLine($"  → {m}"));
            }

            Console.WriteLine("\n=== Приготування з умовою ===");

            Func<string, bool, Action<string>> getNotifier = (coffeeName, isImportant) =>
            {
                if (isImportant)
                {
                    return (msg) => Console.WriteLine($"🚨 {coffeeName}: {msg}");
                }
                else
                {
                    return (msg) => Console.WriteLine($"   {coffeeName}: {msg}");
                }
            };

            machine.MakeCoffee("Допіо", getNotifier("Допіо", true));
            machine.MakeCoffee("Ристретто", getNotifier("Ристретто", false));
        }
    }
}
