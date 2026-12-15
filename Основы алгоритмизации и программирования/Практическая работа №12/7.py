# Ручной поиск индекса
numbers = [10, 20, 30, 40, 50]
search = int(input("Введите число: "))
found = False # Запоминаем найдено ли число

for i in range(len(numbers)): # Перебираем индексы списка
    if numbers[i] == search: # Проверка элемента
        print(f"Индекс числа: {i}") # Вывод индекса
        found = True # число найдено
        break

if not found: # число не найдено
    print("Нет такого числа")
