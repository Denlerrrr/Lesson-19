namespace Lesson_19
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Computer> computers = new List<Computer>()
         {
            new Computer(){ ID = 1, Brand = "Lenovo", ProcesType = "Intel", CPUFrequency = 3.2 , RAM = 16, AmountHD = 64 , AmountGPU = 12, Cost = 35000 , Count = 12},
            new Computer(){ ID = 2, Brand = "Apple", ProcesType = "M1", CPUFrequency = 3.7 , RAM = 8, AmountHD = 64 , AmountGPU = 12, Cost = 125000 , Count = 3},
            new Computer(){ ID = 3, Brand = "Apple", ProcesType = "M1", CPUFrequency = 3.7 , RAM = 12, AmountHD = 64 , AmountGPU = 12, Cost = 210000 , Count = 5},
            new Computer(){ ID = 4, Brand = "MSI", ProcesType = "AMD", CPUFrequency = 3.2 , RAM = 12, AmountHD = 64 , AmountGPU = 8, Cost = 56000 , Count = 32},
            new Computer(){ ID = 5, Brand = "MSI", ProcesType = "Intel", CPUFrequency = 3.2 , RAM = 16, AmountHD = 64 , AmountGPU = 12, Cost = 62000 , Count = 22},
            new Computer(){ ID = 6, Brand = "Asus", ProcesType = "AMD", CPUFrequency = 2.7 , RAM = 12, AmountHD = 64 , AmountGPU = 8, Cost = 41000 , Count = 4},
            new Computer(){ ID = 7, Brand = "Asus", ProcesType = "Intel", CPUFrequency = 3.2 , RAM = 8, AmountHD = 64 , AmountGPU = 8, Cost = 35000 , Count = 1},
            new Computer(){ ID = 8, Brand = "HP", ProcesType = "Intel", CPUFrequency = 2.7 , RAM = 12, AmountHD = 64 , AmountGPU = 8, Cost = 65310 , Count = 10},
            new Computer(){ ID = 9, Brand = "Irbis", ProcesType = "Intel", CPUFrequency = 2.7 , RAM = 14, AmountHD = 64 , AmountGPU = 12, Cost = 76000 , Count = 7},
            new Computer(){ ID = 10, Brand = "Lenovo", ProcesType = "AMD", CPUFrequency = 3.2 , RAM = 8, AmountHD = 64 , AmountGPU = 8, Cost = 56500 , Count = 8},
         };
            Console.WriteLine("Введите название процессора: ");
            string brand = Console.ReadLine();
            List<Computer> computers1 = computers.Where(x => x.ProcesType == brand).ToList();
            Print(computers1);       
            
            Console.WriteLine("Введите объем ОЗУ: ");
            int ram = Convert.ToInt32(Console.ReadLine());
            List<Computer> computers2 = computers.Where(x => x.RAM >= ram).ToList();
            Print(computers2);
            // список, отсортированный по увеличению стоимости:
            List<Computer> computers3 = computers.OrderBy(x => x.Cost).ToList();
            Console.WriteLine("Список по увеличению стоимости: ");
            Print(computers3);
            // список, сгруппированный по типу процессора:
            IEnumerable<IGrouping<string, Computer>> computers4 = computers.GroupBy(x => x.ProcesType);
            foreach (IGrouping<string, Computer> gr in computers4)
            {
                Console.WriteLine(gr.Key);
                foreach (Computer c in gr)
                {
                    Console.WriteLine($"{c.ID}\n\t{c.Brand}\n\t{c.ProcesType}\n\t{c.RAM}\n\t{c.AmountGPU}\n\t{c.AmountHD}\n\t{c.Cost}\n\t{c.Count}");
                }
            }
            // найти самый дорогой и самый бюджетный компьютер
            Computer computers5 = computers.OrderByDescending(x => x.Cost).FirstOrDefault();
            Computer computers6 = computers.OrderByDescending(x => x.Cost).LastOrDefault();
            Console.WriteLine($"самый дорогой компьютер: {computers5.ID} {computers5.Brand} {computers5.ProcesType} {computers5.RAM} {computers5.AmountGPU} {computers5.AmountHD} {computers5.Cost} {computers5.Count}");
            Console.WriteLine($"самый бюджетный компьютер: {computers6.ID} {computers6.Brand} {computers6.ProcesType} {computers6.RAM} {computers6.AmountGPU} {computers6.AmountHD} {computers6.Cost} {computers6.Count}");
            // есть ли хотя бы один компьютер в количестве не менее 30 штук?
            Console.WriteLine(computers.Any(x => x.Count >= 30));
            Console.ReadKey();
        }
        static void Print(List<Computer> computers)
        {
            foreach (Computer c in computers)
            {
                Console.WriteLine($"\tКод компьютера: {c.ID}\n\tМарка компьютера: {c.Brand}\n\tТип процессора: {c.ProcesType}\n\tКоличество ОЗУ: {c.RAM}\n\tОбъем графической памяти: {c.AmountGPU}\n\tОбъем жесткого диска: {c.AmountHD}\n\tСтоимость: {c.Cost}\n\tКоличество экземляров в наличии {c.Count}");

                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }
}
