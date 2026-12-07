# Всё сразу 2
numbers = [8, 9, 10, 11]

numbers[1] = 17 # заменяем второй элемент на 17
numbers.extend([4, 5, 6]) # добавляет три числа в конец
numbers.pop(0) # удаляем первый элемент
numbers.extend(numbers.copy()) # extend() — добавляем копию к исходному списку
numbers.insert(3, 25) # insert(3, 25) — вставляем число 25 на позицию с индексом 3

print(numbers)