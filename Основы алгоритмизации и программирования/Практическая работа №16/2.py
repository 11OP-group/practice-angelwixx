#"Контроль доступа"
allowed = set(input("Введите базу ID: ").split()) # Создаем множество разрешенных id
incoming = input("Введите входящие ID: ").split() # Получаем новые id

for user_id in incoming: # Проверяем каждый входящий id
    if user_id in allowed: # Проверка, есть ли id в базе
        print("OK") # Если есть, выводим ок
    else:
        print("ADDED") # Если нет, выводим added
        allowed.add(user_id) # Добавляем новый id в базу