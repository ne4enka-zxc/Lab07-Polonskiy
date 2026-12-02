// Задание 1.1
// string[] days = { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб", "Вс" };
// for (int i = days.Length - 1; i >= 0; i--) {
//     Console.WriteLine($"{i}: {days[i]}");
// }

// Задание 1.2
// double[] temps = { 12.5, 8.0, -3.5, -7.0, 4.5, 15.0, 10.0 };
// foreach (double t in temps) {
//     Console.Write(t + " ");
// }
// Console.WriteLine();

// Задание 2
// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int sum = 0;
// int count = 0;
// foreach (int price in prices) {
//     sum += price;
//     if (price > 100) {
//         count++;
//     }
// }
// double average = (double)sum / prices.Length;
// Console.WriteLine($"Общая сумма: {sum}");
// Console.WriteLine($"Средняя цена: {average}");
// Console.WriteLine($"Товаров дороже 100: {count}");

// Задание 3
// int[] prices = { 120, 45, 300, 80, 15, 210 };
// int min = prices[0];
// int maxIndex = 0;
// for (int i = 1; i < prices.Length; i++) {
//     if (prices[i] < min) {
//         min = prices[i];
//     }
//     if (prices[i] > prices[maxIndex]) {
//         maxIndex = i;
//     }
// }
// Console.WriteLine($"Минимальная цена: {min}");
// Console.WriteLine($"Индекс самого дорогого товара: {maxIndex}");

// Задание 4
// int[] balance = { 100, -50, 20, -5, 0, 75 };
// for (int i = 0; i < balance.Length; i++) {
//     if (balance[i] < 0) {
//         balance[i] = 0;
//     }
// }
// foreach (int b in balance) {
//     Console.Write(b + " ");
// }
// Console.WriteLine();

// Задание 5
// int[] numbers = new int[5];
// for (int i = 0; i < numbers.Length; i++) {
//     Console.Write($"Введите число {i + 1}: ");
//     numbers[i] = int.Parse(Console.ReadLine());
// }
// Console.Write("Массив в обратном порядке: ");
// for (int i = numbers.Length - 1; i >= 0; i--) {
//     Console.Write(numbers[i] + " ");
// }
// Console.WriteLine();
// int count = 0;
// foreach (int number in numbers) {
//     if (number % 2 == 0) {
//         count++;
//     }
// }
// Console.WriteLine($"Чётных чисел: {count}");

// Задание 6
string[] names = { "Анна", "Игорь", "Мария", "Олег", "Ольга" };
Console.Write("Введите имя: ");
string name = Console.ReadLine();
int index = -1;
for (int i = 0; i < names.Length; i++) {
    if (names[i] == name) {
        index = i;
        break;
    }
}
if (index == -1) {
    Console.WriteLine("Не найдено");
} else {
    Console.WriteLine($"Позиция в массиве: {index}");
}

// Итоговая задача
// int[] grades = { 4, 5, 3, 2, 5, 4, 4, 5 };
// Console.Write("Оценки: ");
// foreach (int grade in grades) {
//     Console.Write(grade + " ");
// }
// Console.WriteLine();
// int sum = 0;
// int max = grades[0];
// int min = grades[0];
// int twos = 0;
// int fives = 0;
// for (int i = 0; i < grades.Length; i++) {
//     sum += grades[i];
//     if (grades[i] > max) {
//         max = grades[i];
//     }
//     if (grades[i] < min) {
//         min = grades[i];
//     }
//     if (grades[i] == 2) {
//         twos++;
//     }
//     if (grades[i] == 5) {
//         fives++;
//     }
// }
// double average = (double)sum / grades.Length;
// Console.WriteLine($"Средняя оценка: {average}");
// Console.WriteLine($"Наибольшая оценка: {max}");
// Console.WriteLine($"Наименьшая оценка: {min}");
// Console.WriteLine($"Двоек: {twos}");
// Console.WriteLine($"Пятёрок: {fives}");
// if (average >= 4.5) {
//     Console.WriteLine("Отличник");
// } else if (average >= 3.5) {
//     Console.WriteLine("Хорошист");
// } else {
//     Console.WriteLine("Есть над чем поработать");
// }
