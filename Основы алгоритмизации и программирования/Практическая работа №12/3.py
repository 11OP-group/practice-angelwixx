# Изменение списка
users = ['Admin', 'Guest', 'User', 'Bot'] # Список пользователей

users[2] = 'Moderator' # Меняем User на Moderator
users[-1] = 'SuperAdmin' # Меняем последний элемент на SuperAdmin
users = users + ['Newbie'] # Добавляем нового пользователя

print(users)