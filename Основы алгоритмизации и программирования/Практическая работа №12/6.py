# Палиндром
word = input("Введите слово: ")
letters = list(word) # Превращаем слово в список букв
reverse = letters[::-1] # Создаем перевернутую копию списка

if letters == reverse: # Сравниваем 2 списка
    print("Это палиндром")
else:
    print("Не палиндром")