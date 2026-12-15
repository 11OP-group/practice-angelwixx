# Анализ цен (min, max, sum)
prices = [1500, 500, 2000, 3500, 1000, 4500]

maximum = max(prices)
minimum = min(prices)
total = sum(prices) # Сумма всех цен
average = total / len(prices) # Средняя цена

print(f"Самая дорогая: {maximum}")
print(f"Самая дешёвая: {minimum}")
print(f"Общая стоимость: {total}")
print(f"Средняя цена: {average}")