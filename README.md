Инструкция по запуску веб-сервиса Advertising Platforms
1. Требования

.NET 7 SDK или выше (скачать с официального сайта
)

IDE (например, Visual Studio 2022 / Visual Studio Code)

(опционально) Postman или curl для тестирования API

2. Сборка проекта

Открой терминал или командную строку.

Перейди в каталог проекта, где находится файл .csproj.

Выполни команду для сборки проекта:

dotnet build


Если сборка прошла успешно, проект готов к запуску.

3. Запуск веб-сервиса

Запустить проект на http 


4. Тестирование API
4.1 Загрузка рекламных площадок

Метод: POST

URL: http://localhost:5000/AdPlatforms/upload

Тело запроса (Content-Type: application/json):

"Яндекс.Директ:/ru\nРевдинский рабочий:/ru/svrd/revda,/ru/svrd/pervik\nГазета уральских москвичей:/ru/msk,/ru/permobl,/ru/chelobl\nКрутая реклама:/ru/svrd"


Пример ответа:

{
  "message": "Файл загружен и данные перезаписаны",
  "count": 4
}

4.2 Получение рекламных площадок по локации

Метод: GET

URL: http://localhost:5000/AdPlatforms/platforms?location=/ru/svrd

Пример ответа:

{
  "location": "/ru/svrd",
  "platforms": [
    {
      "name": "Ревдинский рабочий",
      "locations": ["/ru/svrd/revda", "/ru/svrd/pervik"]
    },
    {
      "name": "Крутая реклама",
      "locations": ["/ru/svrd"]
    }
  ]
}


Метод Upload полностью перезаписывает все хранимые данные. Старые данные будут удалены.

Если в файле будут некорректные строки, сервис вернёт ошибку с описанием.

