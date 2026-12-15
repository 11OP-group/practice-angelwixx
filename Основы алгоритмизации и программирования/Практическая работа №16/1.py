#"Шумоподавление"
words = input("Введите слова: ").split()
unique_words = set(words) # Множество, которое удаляет повторы

print("Количество:", len(unique_words)) # Считаем количество уникальных слов
print("Слова:", *sorted(unique_words)) # Сортировка слов по алфавиту и вывод
