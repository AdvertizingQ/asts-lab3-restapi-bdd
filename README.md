# Лабораторна робота №3 — Тестування Web API

Курс «Автоматизовані системи тестування програмного продукту».

BDD-тести Web API на C# з використанням **RestSharp**, **SpecFlow** (Gherkin) та **NUnit**.

| Частина | API | Що перевіряється |
| --- | --- | --- |
| 1 | [Restful Booker](https://restful-booker.herokuapp.com/apidoc/index.html) | CRUD бронювань: Create (POST), Read (GET), Update (PUT/PATCH), Delete (DELETE), авторизація, негативні випадки |
| 2 | [Frankfurter](https://frankfurter.dev/) — категорія *Currency Exchange* з [public-api-lists](https://github.com/public-api-lists/public-api-lists) | Список валют, останні та історичні курси ЄЦБ, конвертація суми, вихідні дні, часовий ряд, непідтримувані валюти |

## Структура

```
RestApiLab3.Tests/
├── Features/            # специфікація поведінки мовою Gherkin
│   ├── RestfulBooker.feature
│   └── Frankfurter.feature
├── StepDefinitions/     # прив'язка кроків Gherkin до коду
├── Clients/             # обгортки RestSharp для кожного API
├── Models/              # моделі JSON
└── Support/             # спільний контекст сценарію та хуки
```

## Запуск

Потрібен .NET 10 SDK (входить у Visual Studio 2026) і доступ до інтернету.

```
dotnet test
```

У Visual Studio 2022: **Test → Test Explorer → Run All**. Для підсвічування Gherkin встановіть розширення
*Reqnroll for Visual Studio 2022* (воно підтримує й проєкти SpecFlow).

Звіт LivingDoc (необов'язково):

```
dotnet tool install --global SpecFlow.Plus.LivingDoc.CLI
livingdoc test-assembly RestApiLab3.Tests/bin/Debug/net10.0/RestApiLab3.Tests.dll -t RestApiLab3.Tests/bin/Debug/net10.0/TestExecution.json
```
