#"Призрак в сети"
a = set(map(int, input("Отдел 1: ").split()))
b = set(map(int, input("Отдел 2: ").split()))
c = set(map(int, input("Отдел 3: ").split()))
all_id = set(range(11)) # Создаем множество чисел от 0 до 10
present = a | b | c # Объединяем id всех присутствующих
result = all_id - present # Находим отсутствующие id

print(*sorted(result)) # Вывод результата по возрастанию