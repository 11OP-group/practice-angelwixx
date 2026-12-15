# Обмен значений
import random # Модуль случайных чисел
numbers = [random.randint(1, 100) for i in range(5)] # Список из 5 случайных чисел
print("Исходный список:", numbers)

min_index = numbers.index(min(numbers)) # Индекс минимального числа
numbers[0], numbers[min_index] = numbers[min_index], numbers[0] # Меняем первый элемент с минимальным
print("Изменённый список:", numbers)