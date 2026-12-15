#"Двойной агент"
cia = set(input("ЦРУ: ").split())
mi6 = set(input("МИ-6: ").split())
kgb = set(input("КГБ: ").split())
result = (cia & mi6) - kgb # Находим общие имена цру и ми-6, исключая кгб

print(*sorted(result, reverse=True)) # Вывод имен по убыванию алфавита
